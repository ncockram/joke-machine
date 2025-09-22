using System.Net;
using System.Text.Json;
using JokeMachine.Api.Models;

namespace JokeMachine.Api.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public ErrorHandlingMiddleware(
            RequestDelegate next,
            ILogger<ErrorHandlingMiddleware> logger,
            IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            string traceId = context.TraceIdentifier;

            _logger.LogError(exception,
                "An unhandled exception occurred. TraceId: {TraceId}",
                traceId
            );

            ErrorResponse errorResponse = exception switch
            {
                ArgumentException => ErrorResponse.Create(
                    "Invalid request parameters",
                    (int)HttpStatusCode.BadRequest,
                    _environment.IsDevelopment() ? exception.Message : null,
                    traceId
                ),
                UnauthorizedAccessException => ErrorResponse.Create(
                    "Unauthorized access",
                    (int)HttpStatusCode.Unauthorized,
                    _environment.IsDevelopment() ? exception.Message : null,
                    traceId
                ),
                TaskCanceledException => ErrorResponse.Create(
                    "Request timeout",
                    (int)HttpStatusCode.RequestTimeout,
                    _environment.IsDevelopment() ? exception.Message : null,
                    traceId
                ),
                HttpRequestException => ErrorResponse.Create(
                    "External service error",
                    (int)HttpStatusCode.ServiceUnavailable,
                    _environment.IsDevelopment() ? exception.Message : null,
                    traceId
                ),
                _ => ErrorResponse.Create(
                    "An internal server error occurred",
                    (int)HttpStatusCode.InternalServerError,
                    _environment.IsDevelopment() ? exception.ToString() : null,
                    traceId
                )
            };

            context.Response.StatusCode = errorResponse.StatusCode;
            context.Response.ContentType = "application/json";

            string jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(jsonResponse);
        }
    }
}