namespace Payment_Module.DTOs
{
    /// <summary>
    /// Request model for creating a new order
    /// This is what the client sends to POST /orders
    /// </summary>
    public class CreateOrderRequest
    {
        /// <summary>
        /// ID of the parent placing the order
        /// </summary>
        public int ParentId { get; set; }

        /// <summary>
        /// ID of the student receiving the order
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// ID of the canteen fulfilling the order
        /// </summary>
        public int CanteenId { get; set; }

        /// <summary>
        /// Date when the order should be fulfilled
        /// Format: "2026-04-19" or "2026-04-19T00:00:00"
        /// </summary>
        public DateTime FulfilmentDate { get; set; }

        /// <summary>
        /// List of items to order with quantities
        /// </summary>
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    /// <summary>
    /// Represents a single item in the order request
    /// </summary>
    public class OrderItemRequest
    {
        /// <summary>
        /// ID of the menu item to order
        /// </summary>
        public int MenuItemId { get; set; }

        /// <summary>
        /// Quantity to order (must be > 0)
        /// </summary>
        public int Quantity { get; set; }
    }
}
