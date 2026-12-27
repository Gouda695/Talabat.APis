namespace Talabat.Core.Services
{
    public interface IResponseCacheService
    {
        Task CacheResponseAsync(string cacheKey, string response, TimeSpan timeToLive);

        Task<string?> GetCachedResponseAsync(string cacheKey);
    }
}
