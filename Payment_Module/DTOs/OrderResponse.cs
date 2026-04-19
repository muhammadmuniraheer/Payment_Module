using Payment_Module.Domain.Enums;

namespace Payment_Module.DTOs
{
    /// <summary>
    /// Response model for order operations
    /// This is what the API returns after creating or retrieving an order
    /// </summary>
    public class OrderResponse
    {
        /// <summary>
        /// Unique order ID
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// ID of the parent who placed the order
        /// </summary>
        public int ParentId { get; set; }

        /// <summary>
        /// Name of the parent
        /// </summary>
        public string ParentName { get; set; } = string.Empty;

        /// <summary>
        /// ID of the student receiving the order
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// Name of the student
        /// </summary>
        public string StudentName { get; set; } = string.Empty;

        /// <summary>
        /// ID of the canteen
        /// </summary>
        public int CanteenId { get; set; }

        /// <summary>
        /// Name of the canteen
        /// </summary>
        public string CanteenName { get; set; } = string.Empty;

        /// <summary>
        /// When the order should be fulfilled
        /// </summary>
        public DateTime FulfilmentDate { get; set; }

        /// <summary>
        /// Total amount charged in AUD
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Current order status (Placed, Fulfilled, Cancelled)
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// When the order was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// List of items in the order
        /// </summary>
        public List<OrderItemResponse> Items { get; set; } = new();
    }

    /// <summary>
    /// Represents a single item in the order response
    /// </summary>
    public class OrderItemResponse
    {
        /// <summary>
        /// ID of the menu item
        /// </summary>
        public int MenuItemId { get; set; }

        /// <summary>
        /// Name of the menu item
        /// </summary>
        public string MenuItemName { get; set; } = string.Empty;

        /// <summary>
        /// Quantity ordered
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Price per unit at time of order
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Total for this line item (Quantity × UnitPrice)
        /// </summary>
        public decimal LineTotal { get; set; }
    }
}
