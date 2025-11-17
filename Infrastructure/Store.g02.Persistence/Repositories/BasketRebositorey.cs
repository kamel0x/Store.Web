using StackExchange.Redis;
using Store.Domain.Contracts;
using Store.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Store.g02.Persistence.Repositories
{
    public class BasketRebositorey (IConnectionMultiplexer _connection) : IBasketRebositorey
    {
        IDatabase _database= _connection.GetDatabase();
        public Task<CustomrBasket?> CreateAndUpdateAsync(CustomrBasket customrBasket, TimeSpan timeSpan)
        {
           var basket = JsonSerializer.Serialize(customrBasket);
            var add= _database.StringSetAsync(customrBasket.id,basket,timeSpan);
            if (add is not null) return null;
            return GetCustomrBasketAsync(customrBasket.id);
        }

        public Task<bool> Delete(string Id)
        {
           return _database.KeyDeleteAsync(Id);
        }

        public async Task<CustomrBasket ?> GetCustomrBasketAsync(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            var get =await _database.StringGetAsync(id);
            if (get.IsNull) return null;
            var resalt = JsonSerializer.Deserialize<CustomrBasket>(get);
            return resalt;
        }
    }
}
