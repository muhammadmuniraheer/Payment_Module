using Payment_Module.Application.Commands;
using Payment_Module.Application.Queries;
using Payment_Module.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Payment_Module.Controllers
{
    /// <summary>
    /// API controller for order operations
    /// Provides endpoints to create and retrieve orders
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IMediator mediator, ILogger<OrdersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Create a new order
        /// </summary>
        /// <param name="request">Order creation request</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Created order details</returns>
        /// <response code="201">Order created successfully</response>
        /// <response code="400">Validation failed (cut-off exceeded, insufficient stock, allergen conflict, etc.)</response>
        /// <response code="500">Internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateOrder(
            [FromBody] CreateOrderRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                // Extract Idempotency-Key from headers (if provided)
                string? idempotencyKey = null;
                if (Request.Headers.TryGetValue("Idempotency-Key", out var headerValue))
                {
                    idempotencyKey = headerValue.ToString();
                }

                _logger.LogInformation("Received order creation request. ParentId: {ParentId}, StudentId: {StudentId}, IdempotencyKey: {Key}",
                    request.ParentId, request.StudentId, idempotencyKey ?? "None");

                // Create command
                var command = new CreateOrderCommand
                {
                    ParentId = request.ParentId,
                    StudentId = request.StudentId,
                    CanteenId = request.CanteenId,
                    FulfilmentDate = request.FulfilmentDate,
                    Items = request.Items,
                    IdempotencyKey = idempotencyKey
                };

                // Execute command via MediatR
                var result = await _mediator.Send(command, cancellationToken);

                _logger.LogInformation("Order {OrderId} created successfully", result.OrderId);


                // Return 201 Created with location header
                return CreatedAtAction(
                    nameof(GetOrderById),
                    new { id = result.OrderId },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                // Business rule violations (cut-off, stock, wallet, allergens)
                _logger.LogWarning(ex, "Order creation failed due to business rule violation");

                var errorResponse = new ErrorResponse
                {
                    ErrorCode = "ValidationError",
                    Message = ex.Message
                };

                return BadRequest(errorResponse);
            }
            catch (Exception ex)
            {
                // Unexpected errors
                _logger.LogError(ex, "Unexpected error during order creation");

                var errorResponse = new ErrorResponse
                {
                    ErrorCode = "InternalError",
                    Message = "An unexpected error occurred while processing your order"
                };

                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Get order details by ID
        /// </summary>
        /// <param name="id">Order ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Order details</returns>
        /// <response code="200">Order found and returned</response>
        /// <response code="404">Order not found</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOrderById(int id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Retrieving order with ID: {OrderId}", id);

                var query = new GetOrderByIdQuery(id);
                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                {
                    _logger.LogWarning("Order {OrderId} not found", id);
                    return NotFound();
                }

                _logger.LogInformation("Order {OrderId} retrieved successfully", id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order {OrderId}", id);

                var errorResponse = new ErrorResponse
                {
                    ErrorCode = "InternalError",
                    Message = "An error occurred while retrieving the order"
                };

                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }
    }
}
