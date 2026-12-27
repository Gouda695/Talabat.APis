using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Talabat.Core.Services;

namespace Talabat.Service
{
    public class ResponseCacheService : IResponseCacheService
    {
        // Baskets use database 0 with client-supplied keys, so cached responses are kept apart.
        private const int CacheDatabase = 1;

        private readonly IDatabase _database;
        private readonly ILogger<ResponseCacheService> _logger;

        public ResponseCacheService(IConnectionMultiplexer redis, ILogger<ResponseCacheService> logger)
        {
            _database = redis.GetDatabase(CacheDatabase);
            _logger = logger;
        }

        public async Task CacheResponseAsync(string cacheKey, string response, TimeSpan timeToLive)
        {
            try
            {
                await _database.StringSetAsync(cacheKey, response, timeToLive);
            }
            catch (Exception ex) when (ex is RedisException or TimeoutException)
            {
                // A cache failure must not fail the request.
                _logger.LogWarning(ex, "Could not write to the response cache");
            }
        }

        public async Task<string?> GetCachedResponseAsync(string cacheKey)
        {
            try
            {
                var cachedResponse = await _database.StringGetAsync(cacheKey);
                return cachedResponse.IsNullOrEmpty ? null : cachedResponse.ToString();
            }
            catch (Exception ex) when (ex is RedisException or TimeoutException)
            {
                _logger.LogWarning(ex, "Could not read from the response cache");
                return null;
            }
        }
    }
}
