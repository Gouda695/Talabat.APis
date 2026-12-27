using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using Talabat.Core.Services;

namespace Talabat.APis.Helpers
{
    /// <summary>
    /// Caches the 200 OK response of a GET action. The key is built from the path and query only,
    /// so do not use it on endpoints whose response depends on the current user.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class CachedAttribute : Attribute, IAsyncActionFilter
    {
        private readonly int _timeToLiveInSeconds;

        public CachedAttribute(int timeToLiveInSeconds)
        {
            _timeToLiveInSeconds = timeToLiveInSeconds;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var services = context.HttpContext.RequestServices;
            var cacheService = services.GetRequiredService<IResponseCacheService>();
            var cacheKey = GenerateCacheKey(context.HttpContext.Request);

            var cachedResponse = await cacheService.GetCachedResponseAsync(cacheKey);
            if (cachedResponse is not null)
            {
                // Setting Result here means the action never runs.
                context.Result = new ContentResult
                {
                    Content = cachedResponse,
                    ContentType = "application/json; charset=utf-8",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            var executed = await next();

            if (executed.Result is OkObjectResult { Value: not null } ok)
            {
                // Same JSON settings as MVC, so cached and fresh responses look identical.
                var jsonOptions = services.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;
                var json = JsonSerializer.Serialize(ok.Value, jsonOptions);
                await cacheService.CacheResponseAsync(cacheKey, json, TimeSpan.FromSeconds(_timeToLiveInSeconds));
            }
        }

        private static string GenerateCacheKey(HttpRequest request)
        {
            // Query parameters are sorted so ?a=1&b=2 and ?b=2&a=1 share one entry.
            var query = request.Query
                .OrderBy(q => q.Key, StringComparer.OrdinalIgnoreCase)
                .Select(q => $"{Uri.EscapeDataString(q.Key.ToLowerInvariant())}={Uri.EscapeDataString(q.Value.ToString())}");

            return $"response:{request.Path.Value?.ToLowerInvariant().TrimEnd('/')}?{string.Join("&", query)}";
        }
    }
}
