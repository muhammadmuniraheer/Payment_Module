namespace Payment_Module.Domain.Entities
{
    /// <summary>
    /// Represents a single line item in an order
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Unique identifier for the order item
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Foreign key to the order
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// Foreign key to the menu item
        /// </summary>
        public int MenuItemId { get; set; }

        /// <summary>
        /// Quantity of this item ordered
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Price per unit at the time of order
        /// Stored to preserve historical pricing
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Navigation property: The order this item belongs to
        /// </summary>
        public virtual Order Order { get; set; } = null!;

        /// <summary>
        /// Navigation property: The menu item being ordered
        /// </summary>
        public virtual MenuItem MenuItem { get; set; } = null!;

        /// <summary>
        /// Helper property to calculate line total
        /// </summary>
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
