using ECommercee.Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presistance.Repository
{
    public class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;
        public CacheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string cacheKey)
        {
           var cachvalue =await _database.StringGetAsync(cacheKey);
            return cachvalue.IsNullOrEmpty?null : cachvalue.ToString(); 
        }

        public async Task setAsync(string cacheKey, string cachevalue, TimeSpan timetplive)
        {
           await _database.StringSetAsync(cacheKey, cachevalue, timetplive); 
        }
    }
}
