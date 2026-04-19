namespace Payment_Module.Domain.Entities
{
    /// <summary>
    /// Represents a parent who can place orders for their students
    /// </summary>
    public class Parent
    {
        /// <summary>
        /// Unique identifier for the parent
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Parent's email address
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Parent's full name
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Current wallet balance in AUD
        /// This is the prepaid amount available for orders
        /// </summary>
        public decimal WalletBalance { get; set; }

        /// <summary>
        /// Navigation property: Students linked to this parent
        /// </summary>
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();

        /// <summary>
        /// Navigation property: Orders placed by this parent
        /// </summary>
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
