using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Presistance.Repository
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _datebase;
        public BasketRepository(IConnectionMultiplexer connection)
        {
             _datebase= connection.GetDatabase();
        }
        public async Task<CustomerBasket> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan timetolive = default)
        {
            var JsonBasket = JsonSerializer.Serialize(basket);
            var IsCreatedOrUpdated = await _datebase.StringSetAsync(basket.id, JsonBasket,
                (timetolive==default)?TimeSpan.FromDays(7):timetolive);
            if (IsCreatedOrUpdated)
            {
                var Basket = await _datebase.StringGetAsync(basket.id);
                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);
            }
            else
                return null;
        }

        public async Task<bool> DeleteBasketAsyn(string basketid) => await _datebase.KeyDeleteAsync(basketid);
        

        public async Task<CustomerBasket?> GetBasketAsync(string basketid)
        {

            var Basket = await _datebase.StringGetAsync(basketid);
            if (string.IsNullOrEmpty(Basket))
            {
                return null;
            }
            else return JsonSerializer.Deserialize<CustomerBasket>(Basket!);

        }
    }
}
