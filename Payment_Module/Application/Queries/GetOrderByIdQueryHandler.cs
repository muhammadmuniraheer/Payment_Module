using Payment_Module.Data;
using Payment_Module.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Payment_Module.Application.Queries
{
    /// <summary>
    /// Handles the GetOrderByIdQuery
    /// Retrieves order details from the database
    /// </summary>
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderResponse?>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GetOrderByIdQueryHandler> _logger;

        public GetOrderByIdQueryHandler(
            ApplicationDbContext context,
            ILogger<GetOrderByIdQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<OrderResponse?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Retrieving order with ID: {OrderId}", request.OrderId);

            var order = await _context.Orders
                .Include(o => o.Parent)
                .Include(o => o.Student)
                .Include(o => o.Canteen)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

            if (order == null)
            {
                _logger.LogWarning("Order with ID {OrderId} not found", request.OrderId);
                return null;
            }

            _logger.LogInformation("Order {OrderId} retrieved successfully", request.OrderId);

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
