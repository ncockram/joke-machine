using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace JokeMachine.Api.Services
{
    public class CacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<CacheService> _logger;

        public CacheService(IMemoryCache memoryCache, ILogger<CacheService> logger)
        {
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public Task<T?> GetAsync<T>(string key)
        {
            try
            {
                if (_memoryCache.TryGetValue(key, out string? cachedJson) && !string.IsNullOrEmpty(cachedJson))
                {
                    var result = JsonSerializer.Deserialize<T>(cachedJson);
                    _logger.LogDebug("Cache hit for key: {Key}", key);
                    return Task.FromResult(result);
                }

                _logger.LogDebug("Cache miss for key: {Key}", key);
                return Task.FromResult<T?>(default);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error retrieving from cache for key: {Key}", key);
                return Task.FromResult<T?>(default);
            }
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            try
            {
                var json = JsonSerializer.Serialize(value);
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(5),
                    SlidingExpiration = TimeSpan.FromMinutes(2),
                    Priority = CacheItemPriority.Normal
                };

                _memoryCache.Set(key, json, cacheOptions);
                _logger.LogDebug("Cached value for key: {Key} with expiration: {Expiration}",
                    key, cacheOptions.AbsoluteExpirationRelativeToNow);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error setting cache for key: {Key}", key);
            }

            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key)
        {
            try
            {
                _memoryCache.Remove(key);
                _logger.LogDebug("Removed cache entry for key: {Key}", key);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error removing cache entry for key: {Key}", key);
            }

            return Task.CompletedTask;
        }

        public Task ClearAsync()
        {
            try
            {
                // MemoryCache doesn't have a clear method, so we'll implement this as needed
                // For now, this is a placeholder for future enhancement
                _logger.LogInformation("Cache clear requested");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error clearing cache");
            }

            return Task.CompletedTask;
        }
    }
}