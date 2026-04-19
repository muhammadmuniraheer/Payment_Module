using Payment_Module.Domain.Enums;

namespace Payment_Module.Domain.Entities
{
    /// <summary>
    /// Represents an order placed by a parent for a student
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Unique identifier for the order
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Foreign key to the parent who placed the order
        /// </summary>
        public int ParentId { get; set; }

        /// <summary>
        /// Foreign key to the student receiving the order
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// Foreign key to the canteen fulfilling the order
        /// </summary>
        public int CanteenId { get; set; }

        /// <summary>
        /// Date when the order should be fulfilled (typically same day)
        /// </summary>
        public DateTime FulfilmentDate { get; set; }

        /// <summary>
        /// Total amount charged for this order in AUD
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Current status of the order
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// When the order was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Navigation property: The parent who placed the order
        /// </summary>
        public virtual Parent Parent { get; set; } = null!;

        /// <summary>
        /// Navigation property: The student receiving the order
        /// </summary>
        public virtual Student Student { get; set; } = null!;

        /// <summary>
        /// Navigation property: The canteen fulfilling the order
        /// </summary>
        public virtual Canteen Canteen { get; set; } = null!;

        /// <summary>
        /// Navigation property: Individual items in this order
        /// </summary>
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Helper method to calculate total amount from order items
        /// </summary>
        public void CalculateTotalAmount()
        {
            TotalAmount = OrderItems.Sum(oi => oi.UnitPrice * oi.Quantity);
        }
    }
}
