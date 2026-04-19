using Payment_Module.DTOs;
using MediatR;

namespace Payment_Module.Application.Commands
{
    /// <summary>
    /// Command to create a new order
    /// This represents the "write" operation in CQRS pattern
    /// </summary>
    public class CreateOrderCommand : IRequest<OrderResponse>
    {
        public int ParentId { get; set; }
        public int StudentId { get; set; }
        public int CanteenId { get; set; }
        public DateTime FulfilmentDate { get; set; }
        public List<OrderItemRequest> Items { get; set; } = new();
        public string? IdempotencyKey { get; set; }
    }
}
