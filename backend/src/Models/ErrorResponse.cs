namespace JokeMachine.Api.Models
{
    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string TraceId { get; set; } = string.Empty;

        public static ErrorResponse Create(string message, int statusCode = 500, string? details = null, string? traceId = null)
        {
            return new ErrorResponse
            {
                Message = message,
                Details = details,
                StatusCode = statusCode,
                TraceId = traceId ?? Guid.NewGuid().ToString()
            };
        }
    }
}