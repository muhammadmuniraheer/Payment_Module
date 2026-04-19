namespace Payment_Module.Domain.Enums
{
    /// <summary>
    /// Represents the current state of an order
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// Order has been successfully placed and confirmed
        /// </summary>
        Placed = 1,

        /// <summary>
        /// Order has been fulfilled/completed by the canteen
        /// </summary>
        Fulfilled = 2,

        /// <summary>
        /// Order has been cancelled
        /// </summary>
        Cancelled = 3
    }
}
