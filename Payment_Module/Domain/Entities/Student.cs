namespace Payment_Module.Domain.Entities
{
    /// <summary>
    /// Represents a student who receives orders from their parent
    /// </summary>
    public class Student
    {
        /// <summary>
        /// Unique identifier for the student
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Student's full name
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Foreign key to the parent
        /// </summary>
        public int ParentId { get; set; }

        /// <summary>
        /// Comma-separated list of allergens (e.g., "nuts,dairy,gluten")
        /// Optional - can be null if student has no allergens
        /// </summary>
        public string? Allergens { get; set; }

        /// <summary>
        /// Navigation property: The parent of this student
        /// </summary>
        public virtual Parent Parent { get; set; } = null!;

        /// <summary>
        /// Navigation property: Orders placed for this student
        /// </summary>
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        /// <summary>
        /// Helper method to check if student has a specific allergen
        /// </summary>
        public bool HasAllergen(string allergen)
        {
            if (string.IsNullOrWhiteSpace(Allergens))
                return false;

            var studentAllergens = Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                           .Select(a => a.Trim().ToLowerInvariant());

            return studentAllergens.Contains(allergen.Trim().ToLowerInvariant());
        }
    }
}
