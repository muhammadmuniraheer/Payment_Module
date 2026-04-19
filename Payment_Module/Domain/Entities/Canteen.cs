namespace Payment_Module.Domain.Entities
{
    /// <summary>
    /// Represents a school canteen that offers menu items
    /// </summary>
    public class Canteen
    {
        /// <summary>
        /// Unique identifier for the canteen
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the canteen (e.g., "Main Campus Canteen")
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Daily cut-off time for orders (e.g., 09:30:00)
        /// Orders must be placed before this time for same-day fulfilment
        /// </summary>
        public TimeSpan CutOffTime { get; set; }

        /// <summary>
        /// Navigation property: Menu items offered by this canteen
        /// </summary>
        public virtual ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();

        /// <summary>
        /// Navigation property: Orders placed at this canteen
        /// </summary>
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        /// <summary>
        /// Helper method to check if current time is before cut-off
        /// </summary>
        public bool IsBeforeCutOff(DateTime currentTime)
        {
            var currentTimeOfDay = currentTime.TimeOfDay;
            return currentTimeOfDay < CutOffTime;
        }
    }
}
