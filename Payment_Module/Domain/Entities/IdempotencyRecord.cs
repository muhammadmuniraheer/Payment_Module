namespace Payment_Module.Domain.Entities
{
    /// <summary>
    /// Stores idempotency keys to prevent duplicate order creation
    /// When a client sends the same Idempotency-Key within 24 hours,
    /// the original order is returned instead of creating a duplicate
    /// </summary>
    public class IdempotencyRecord
    {
        /// <summary>
        /// Unique identifier for the idempotency record
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The idempotency key from the request header
        /// Must be unique and indexed for fast lookups
        /// </summary>
        public string IdempotencyKey { get; set; } = string.Empty;

        /// <summary>
        /// Foreign key to the order that was created with this key
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// When this idempotency record was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// When this idempotency record expires (typically 24 hours after creation)
        /// After expiration, the key can be reused
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Navigation property: The order associated with this idempotency key
        /// </summary>
        public virtual Order Order { get; set; } = null!;

        /// <summary>
        /// Helper method to check if the record is still valid
        /// </summary>
        public bool IsValid(DateTime currentTime)
        {
            return currentTime < ExpiresAt;
        }
    }
}
