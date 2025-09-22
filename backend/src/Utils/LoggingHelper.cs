// Common logging utilities for backend services
using Microsoft.Extensions.Logging;

namespace JokeMachine.Api.Utils
{
    /// <summary>
    /// Centralized logging utilities to eliminate duplicate logging patterns
    /// </summary>
    public static class LoggingHelper
    {
        /// <summary>
        /// Log API operation start with standard format
        /// </summary>
        public static void LogApiOperationStart(this ILogger logger, string operation, string? requestId = null)
        {
            requestId ??= Guid.NewGuid().ToString();
            logger.LogInformation(
                "[{RequestId}] Starting {Operation}",
                requestId,
                operation
            );
        }

        /// <summary>
        /// Log API operation completion with timing
        /// </summary>
        public static void LogApiOperationComplete(this ILogger logger, string operation, long elapsedMs, string? requestId = null)
        {
            requestId ??= Guid.NewGuid().ToString();
            logger.LogInformation(
                "[{RequestId}] {Operation} completed in {ElapsedMs}ms",
                requestId,
                operation,
                elapsedMs
            );
        }

        /// <summary>
        /// Log API operation error with standard format
        /// </summary>
        public static void LogApiOperationError(this ILogger logger, Exception exception, string operation, string? requestId = null)
        {
            requestId ??= Guid.NewGuid().ToString();
            logger.LogError(exception,
                "[{RequestId}] {Operation} failed with error: {ErrorMessage}",
                requestId,
                operation,
                exception.Message
            );
        }

        /// <summary>
        /// Log HTTP request start with method and path
        /// </summary>
        public static void LogHttpRequestStart(this ILogger logger, string method, string path, string requestId)
        {
            logger.LogInformation(
                "[{RequestId}] {Method} {Path} started",
                requestId,
                method,
                path
            );
        }

        /// <summary>
        /// Log HTTP request completion with status and timing
        /// </summary>
        public static void LogHttpRequestComplete(this ILogger logger, string method, string path, int statusCode, long elapsedMs, string requestId)
        {
            logger.LogInformation(
                "[{RequestId}] {Method} {Path} completed in {ElapsedMs}ms with status {StatusCode}",
                requestId,
                method,
                path,
                elapsedMs,
                statusCode
            );
        }

        /// <summary>
        /// Log HTTP request error
        /// </summary>
        public static void LogHttpRequestError(this ILogger logger, Exception exception, string method, string path, long elapsedMs, string requestId)
        {
            logger.LogError(exception,
                "[{RequestId}] {Method} {Path} failed after {ElapsedMs}ms",
                requestId,
                method,
                path,
                elapsedMs
            );
        }

        /// <summary>
        /// Log cache operation (hit/miss/set/clear)
        /// </summary>
        public static void LogCacheOperation(this ILogger logger, string operation, string key, bool success = true)
        {
            logger.LogDebug(
                "Cache {Operation} for key '{Key}': {Status}",
                operation,
                key,
                success ? "Success" : "Failed"
            );
        }

        /// <summary>
        /// Log external API call with endpoint and timing
        /// </summary>
        public static void LogExternalApiCall(this ILogger logger, string apiName, string endpoint, long elapsedMs, bool success)
        {
            if (success)
            {
                logger.LogInformation(
                    "External API call to {ApiName} ({Endpoint}) completed in {ElapsedMs}ms",
                    apiName,
                    endpoint,
                    elapsedMs
                );
            }
            else
            {
                logger.LogWarning(
                    "External API call to {ApiName} ({Endpoint}) failed after {ElapsedMs}ms",
                    apiName,
                    endpoint,
                    elapsedMs
                );
            }
        }

        /// <summary>
        /// Log service health check result
        /// </summary>
        public static void LogHealthCheck(this ILogger logger, string service, bool isHealthy, string? details = null)
        {
            if (isHealthy)
            {
                logger.LogInformation(
                    "Health check for {Service}: Healthy {Details}",
                    service,
                    string.IsNullOrEmpty(details) ? "" : $"- {details}"
                );
            }
            else
            {
                logger.LogWarning(
                    "Health check for {Service}: Unhealthy {Details}",
                    service,
                    string.IsNullOrEmpty(details) ? "" : $"- {details}"
                );
            }
        }

        /// <summary>
        /// Log application startup information
        /// </summary>
        public static void LogApplicationStart(this ILogger logger, string applicationName, string version, string environment)
        {
            logger.LogInformation(
                "{ApplicationName} v{Version} starting in {Environment} environment",
                applicationName,
                version,
                environment
            );
        }

        /// <summary>
        /// Log application shutdown information
        /// </summary>
        public static void LogApplicationShutdown(this ILogger logger, string applicationName, string reason = "Normal shutdown")
        {
            logger.LogInformation(
                "{ApplicationName} shutting down: {Reason}",
                applicationName,
                reason
            );
        }

        /// <summary>
        /// Log configuration value load (excluding sensitive data)
        /// </summary>
        public static void LogConfigurationLoad(this ILogger logger, string configKey, object? value, bool isSensitive = false)
        {
            if (isSensitive)
            {
                logger.LogDebug(
                    "Configuration '{ConfigKey}' loaded: [REDACTED]",
                    configKey
                );
            }
            else
            {
                logger.LogDebug(
                    "Configuration '{ConfigKey}' loaded: {Value}",
                    configKey,
                    value?.ToString() ?? "null"
                );
            }
        }

        /// <summary>
        /// Log dependency injection registration
        /// </summary>
        public static void LogServiceRegistration(this ILogger logger, string serviceType, string implementationType, string lifetime)
        {
            logger.LogDebug(
                "Registered service {ServiceType} -> {ImplementationType} ({Lifetime})",
                serviceType,
                implementationType,
                lifetime
            );
        }
    }
}