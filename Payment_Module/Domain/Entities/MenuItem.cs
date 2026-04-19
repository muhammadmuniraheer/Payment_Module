namespace Payment_Module.Domain.Entities
{
    /// <summary>
    /// Represents a food/drink item available at a canteen
    /// </summary>
    public class MenuItem
    {
        /// <summary>
        /// Unique identifier for the menu item
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Foreign key to the canteen offering this item
        /// </summary>
        public int CanteenId { get; set; }

        /// <summary>
        /// Name of the menu item (e.g., "Chicken Sandwich", "Apple Juice")
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Price of the item in AUD
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Available daily stock count
        /// Null means unlimited stock
        /// </summary>
        public int? DailyStock { get; set; }

        /// <summary>
        /// Comma-separated allergen tags (e.g., "nuts,dairy,gluten")
        /// Optional - can be null if item has no allergens
        /// </summary>
        public string? Allergens { get; set; }

        /// <summary>
        /// Navigation property: The canteen offering this item
        /// </summary>
        public virtual Canteen Canteen { get; set; } = null!;

        /// <summary>
        /// Navigation property: Order items that reference this menu item
        /// </summary>
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Helper method to check if item has sufficient stock
        /// </summary>
        public bool HasSufficientStock(int requestedQuantity)
        {
            // If DailyStock is null, stock is unlimited
            if (DailyStock == null)
                return true;

            return DailyStock.Value >= requestedQuantity;
        }

        /// <summary>
        /// Helper method to reduce stock
        /// </summary>
        public void ReduceStock(int quantity)
        {
            if (DailyStock.HasValue)
            {
                DailyStock -= quantity;
            }
        }

        /// <summary>
        /// Helper method to check if item contains a specific allergen
        /// </summary>
        public bool ContainsAllergen(string allergen)
        {
            if (string.IsNullOrWhiteSpace(Allergens))
                return false;

            var itemAllergens = Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(a => a.Trim().ToLowerInvariant());

            return itemAllergens.Contains(allergen.Trim().ToLowerInvariant());
        }
    }
}
