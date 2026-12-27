using StackExchange.Redis;
using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Repositories;

namespace Talabat.Repository
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;

        // ✅ JSON options to ensure consistent (de)serialization
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        public BasketRepository(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        private static string Key(string id) => $"basket:{id}";

        public async Task<bool> DeleteBasketAsync(string BasketId)
        {
            return await _database.KeyDeleteAsync(Key(BasketId));
        }

        public async Task<CustomerBasket?> GetBasketAsync(string BasketId)
        {
            var basket = await _database.StringGetAsync(Key(BasketId));

            return basket.IsNull
                ? null
                : JsonSerializer.Deserialize<CustomerBasket>(basket, _options);
        }

        public async Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket basket)
        {
            var jsonBasket = JsonSerializer.Serialize(basket, _options);

            var created = await _database.StringSetAsync(Key(basket.Id), jsonBasket, TimeSpan.FromDays(1));

            if (!created) return null;

            return await GetBasketAsync(basket.Id);
        }
    }
}
