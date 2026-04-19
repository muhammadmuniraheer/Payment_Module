namespace Payment_Module.DTOs
{
    /// <summary>
    /// Standard error response for API validation failures
    /// </summary>
    public class ErrorResponse
    {
        /// <summary>
        /// Error type/code (e.g., "ValidationError", "CutOffExceeded")
        /// </summary>
        public string ErrorCode { get; set; } = string.Empty;

        /// <summary>
        /// Human-readable error message
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Additional details about the error (optional)
        /// </summary>
        public Dictionary<string, string[]>? ValidationErrors { get; set; }

        /// <summary>
        /// Timestamp when the error occurred
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
