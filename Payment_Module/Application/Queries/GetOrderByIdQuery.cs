using Payment_Module.DTOs;
using MediatR;

namespace Payment_Module.Application.Queries
{
    /// <summary>
    /// Query to retrieve an order by its ID
    /// This represents the "read" operation in CQRS pattern
    /// </summary>
    public class GetOrderByIdQuery : IRequest<OrderResponse?>
    {
        public int OrderId { get; set; }

        public GetOrderByIdQuery(int orderId)
        {
            OrderId = orderId;
        }
    }
}
