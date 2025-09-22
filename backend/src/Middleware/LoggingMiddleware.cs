using System.Diagnostics;
using JokeMachine.Api.Utils;

namespace JokeMachine.Api.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            string requestId = Guid.NewGuid().ToString();

            // Log request start using centralized helper
            _logger.LogHttpRequestStart(
                context.Request.Method,
                context.Request.Path,
                requestId
            );

            // Store original response body stream
            Stream originalResponseBody = context.Response.Body;

            try
            {
                using MemoryStream responseBody = new MemoryStream();
                context.Response.Body = responseBody;

                await _next(context);

                stopwatch.Stop();

                // Log response using centralized helper
                _logger.LogHttpRequestComplete(
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds,
                    requestId
                );

                // Copy response back to original stream
                responseBody.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalResponseBody);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogHttpRequestError(ex,
                    context.Request.Method,
                    context.Request.Path,
                    stopwatch.ElapsedMilliseconds,
                    requestId
                );
                throw;
            }
            finally
            {
                context.Response.Body = originalResponseBody;
            }
        }
    }
}