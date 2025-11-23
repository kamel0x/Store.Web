using StackExchange.Redis;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Store.G02.persistence.Repositories
{
    public class BasketRepo(IConnectionMultiplexer connection) : IBasketRepo
    {
        private readonly IDatabase _database = connection.GetDatabase(); 
        public async Task<CustomerBasket?> GetBasketAsync(string id)
        {
            var redisvalue = await _database.StringGetAsync(id);
            if (redisvalue.IsNullOrEmpty) return null; 
            var basket = JsonSerializer.Deserialize<CustomerBasket>(redisvalue);
            if(basket is null) return null;
            return basket;
        }

        public async Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket basket, TimeSpan? timetolive = null/*duration*/)
        {
            var redisvalue = JsonSerializer.Serialize(basket);
            var flag = await _database.StringSetAsync(basket.Id, redisvalue, TimeSpan.FromDays(30)/*duration*/);
            if (!flag) return null;
            return await GetBasketAsync(basket.Id);

        }
        public async Task<bool> DeleteBasketAsync(string id)
        {
            return await _database.KeyDeleteAsync(id);
        }

    }
}
