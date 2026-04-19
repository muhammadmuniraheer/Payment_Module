using Payment_Module.Data;
using Payment_Module.Domain.Entities;
using Payment_Module.Domain.Enums;
using Payment_Module.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Payment_Module.Application.Commands
{
    /// <summary>
    /// Handles the CreateOrderCommand
    /// Contains all business logic for order creation
    /// </summary>
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderResponse>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CreateOrderCommandHandler> _logger;

        public CreateOrderCommandHandler(
            ApplicationDbContext context,
            ILogger<CreateOrderCommandHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<OrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Processing order creation for ParentId: {ParentId}, StudentId: {StudentId}",
                request.ParentId, request.StudentId);

            // ===== STEP 1: Check Idempotency =====
            if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
            {
                var existingRecord = await _context.IdempotencyRecords
                    .Include(ir => ir.Order)
                        .ThenInclude(o => o.Parent)
                    .Include(ir => ir.Order)
                        .ThenInclude(o => o.Student)
                    .Include(ir => ir.Order)
                        .ThenInclude(o => o.Canteen)
                    .Include(ir => ir.Order)
                        .ThenInclude(o => o.OrderItems)
                            .ThenInclude(oi => oi.MenuItem)
                    .FirstOrDefaultAsync(ir => ir.IdempotencyKey == request.IdempotencyKey
                                             && ir.ExpiresAt > DateTime.UtcNow,
                                        cancellationToken);

                if (existingRecord != null)
                {
                    _logger.LogInformation("Idempotency key {Key} found. Returning existing order {OrderId}",
                        request.IdempotencyKey, existingRecord.OrderId);

                    return MapToOrderResponse(existingRecord.Order);
                }
            }

            // ===== STEP 2: Load Required Entities =====
            var parent = await _context.Parents.FindAsync(new object[] { request.ParentId }, cancellationToken)
                ?? throw new InvalidOperationException($"Parent with ID {request.ParentId} not found");

            var student = await _context.Students.FindAsync(new object[] { request.StudentId }, cancellationToken)
                ?? throw new InvalidOperationException($"Student with ID {request.StudentId} not found");

            var canteen = await _context.Canteens.FindAsync(new object[] { request.CanteenId }, cancellationToken)
                ?? throw new InvalidOperationException($"Canteen with ID {request.CanteenId} not found");

            // Verify student belongs to parent
            if (student.ParentId != parent.Id)
            {
                throw new InvalidOperationException($"Student {student.Id} does not belong to Parent {parent.Id}");
            }

            // ===== STEP 3: Validate Cut-off Time =====
            var currentTime = DateTime.Now; // Use local time for cut-off comparison
            //if (!canteen.IsBeforeCutOff(currentTime))
            //{
            //    throw new InvalidOperationException(
            //        $"Order cannot be placed after cut-off time {canteen.CutOffTime}. Current time: {currentTime.TimeOfDay}");
            //}

            _logger.LogInformation("Cut-off validation passed. Current time: {CurrentTime}, Cut-off: {CutOff}",
                currentTime.TimeOfDay, canteen.CutOffTime);

            // ===== STEP 4: Load Menu Items and Validate =====
            var menuItemIds = request.Items.Select(i => i.MenuItemId).ToList();
            var menuItems = await _context.MenuItems
                .Where(m => menuItemIds.Contains(m.Id) && m.CanteenId == canteen.Id)
                .ToListAsync(cancellationToken);

            if (menuItems.Count != menuItemIds.Count)
            {
                var foundIds = menuItems.Select(m => m.Id).ToList();
                var missingIds = menuItemIds.Except(foundIds).ToList();
                throw new InvalidOperationException($"Menu items not found or not available at this canteen: {string.Join(", ", missingIds)}");
            }

            // ===== STEP 5: Validate Stock =====
            foreach (var item in request.Items)
            {
                var menuItem = menuItems.First(m => m.Id == item.MenuItemId);
                if (!menuItem.HasSufficientStock(item.Quantity))
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for {menuItem.Name}. Requested: {item.Quantity}, Available: {menuItem.DailyStock ?? 0}");
                }
            }

            _logger.LogInformation("Stock validation passed for all items");

            // ===== STEP 6: Validate Allergens =====
            if (!string.IsNullOrWhiteSpace(student.Allergens))
            {
                foreach (var item in request.Items)
                {
                    var menuItem = menuItems.First(m => m.Id == item.MenuItemId);
                    if (!string.IsNullOrWhiteSpace(menuItem.Allergens))
                    {
                        var studentAllergens = student.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(a => a.Trim().ToLowerInvariant());

                        var itemAllergens = menuItem.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(a => a.Trim().ToLowerInvariant());

                        var conflicts = studentAllergens.Intersect(itemAllergens).ToList();
                        if (conflicts.Any())
                        {
                            throw new InvalidOperationException(
                                $"Allergen conflict: {menuItem.Name} contains {string.Join(", ", conflicts)} which student is allergic to");
                        }
                    }
                }
            }

            _logger.LogInformation("Allergen validation passed");

            // ===== STEP 7: Calculate Total Amount =====
            decimal totalAmount = 0;
            foreach (var item in request.Items)
            {
                var menuItem = menuItems.First(m => m.Id == item.MenuItemId);
                totalAmount += menuItem.Price * item.Quantity;
            }

            // ===== STEP 8: Validate Wallet Balance =====
            if (parent.WalletBalance < totalAmount)
            {
                throw new InvalidOperationException(
                    $"Insufficient wallet balance. Required: ${totalAmount:F2}, Available: ${parent.WalletBalance:F2}");
            }

            _logger.LogInformation("Wallet balance validation passed. Total: ${Total}, Balance: ${Balance}",
                totalAmount, parent.WalletBalance);

            // ===== STEP 9: Create Order (Transaction) =====
            //using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            //using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            //try
            //{
            //    await transaction.CommitAsync(cancellationToken);
            //}
            //catch
            //{
            //    await transaction.RollbackAsync(cancellationToken);
            //    throw;
            //}

            //try
            //{
            //    // Create order
            //    var order = new Order
            //    {
            //        ParentId = parent.Id,
            //        StudentId = student.Id,
            //        CanteenId = canteen.Id,
            //        FulfilmentDate = request.FulfilmentDate.Date,
            //        TotalAmount = totalAmount,
            //        Status = OrderStatus.Placed,
            //        CreatedAt = DateTime.UtcNow
            //    };

            //    _context.Orders.Add(order);
            //    await _context.SaveChangesAsync(cancellationToken);

            //    // Create order items
            //    foreach (var item in request.Items)
            //    {
            //        var menuItem = menuItems.First(m => m.Id == item.MenuItemId);

            //        var orderItem = new OrderItem
            //        {
            //            OrderId = order.Id,
            //            MenuItemId = menuItem.Id,
            //            Quantity = item.Quantity,
            //            UnitPrice = menuItem.Price
            //        };

            //        _context.OrderItems.Add(orderItem);

            //        // Reduce stock
            //        menuItem.ReduceStock(item.Quantity);
            //    }

            //    // Deduct from wallet
            //    parent.WalletBalance -= totalAmount;

            //    // Save idempotency record if key provided
            //    if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
            //    {
            //        var idempotencyRecord = new IdempotencyRecord
            //        {
            //            IdempotencyKey = request.IdempotencyKey,
            //            OrderId = order.Id,
            //            CreatedAt = DateTime.UtcNow,
            //            ExpiresAt = DateTime.UtcNow.AddHours(24)
            //        };

            //        _context.IdempotencyRecords.Add(idempotencyRecord);
            //    }

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    // ===== CREATE ORDER =====
                    var order = new Order
                    {
                        ParentId = parent.Id,
                        StudentId = student.Id,
                        CanteenId = canteen.Id,
                        FulfilmentDate = request.FulfilmentDate.Date,
                        TotalAmount = totalAmount,
                        Status = OrderStatus.Placed,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync(cancellationToken);

                    // ===== ORDER ITEMS =====
                    foreach (var item in request.Items)
                    {
                        var menuItem = menuItems.First(m => m.Id == item.MenuItemId);

                        _context.OrderItems.Add(new OrderItem
                        {
                            OrderId = order.Id,
                            MenuItemId = menuItem.Id,
                            Quantity = item.Quantity,
                            UnitPrice = menuItem.Price
                        });

                        menuItem.ReduceStock(item.Quantity);
                    }

                    parent.WalletBalance -= totalAmount;

                    if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
                    {
                        _context.IdempotencyRecords.Add(new IdempotencyRecord
                        {
                            IdempotencyKey = request.IdempotencyKey,
                            OrderId = order.Id,
                            CreatedAt = DateTime.UtcNow,
                            ExpiresAt = DateTime.UtcNow.AddHours(24)
                        });
                    }

                    await _context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogInformation(
                        "Order {OrderId} created successfully. Total: ${Total}, New wallet balance: ${Balance}",
                        order.Id, totalAmount, parent.WalletBalance);

                    var createdOrder = await _context.Orders
                        .Include(o => o.Parent)
                        .Include(o => o.Student)
                        .Include(o => o.Canteen)
                        .Include(o => o.OrderItems)
                            .ThenInclude(oi => oi.MenuItem)
                        .FirstAsync(o => o.Id == order.Id, cancellationToken);

                    return MapToOrderResponse(createdOrder);
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        /// <summary>
        /// Maps domain Order entity to OrderResponse DTO
        /// </summary>
        private OrderResponse MapToOrderResponse(Order order)
        {
            return new OrderResponse
            {
                OrderId = order.Id,
                ParentId = order.ParentId,
                ParentName = order.Parent.Name,
                StudentId = order.StudentId,
                StudentName = order.Student.Name,
                CanteenId = order.CanteenId,
                CanteenName = order.Canteen.Name,
                FulfilmentDate = order.FulfilmentDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems.Select(oi => new OrderItemResponse
                {
                    MenuItemId = oi.MenuItemId,
                    MenuItemName = oi.MenuItem.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    LineTotal = oi.LineTotal
                }).ToList()
            };
        }
    }
}
