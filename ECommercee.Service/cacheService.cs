using ECommercee.Domain.Contracts;
using ECommercee.ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace ECommercee.Service
{
    public class cacheService : IcacheService
    {
        private readonly ICacheRepository _cacheRepository;

        public cacheService(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }
        public async Task<string?> getAsync(string key)
        {
            return await _cacheRepository.GetAsync(key);
        }

        public async Task setAsync(string cachekey, object cachevalue, TimeSpan time)
        {
            var jsonvalue= JsonSerializer.Serialize(cachevalue);
           await  _cacheRepository.setAsync(cachekey, jsonvalue, time);
        }
    }
}
