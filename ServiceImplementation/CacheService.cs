using DomainLayer.Contract;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceImplementation
{
    class CacheService(ICacheRepository _cacheRepository) : ICacheService
    {
        public async Task<string?> GetAsync(string cacheKey) => await _cacheRepository.GetAsync(cacheKey);
      

        public async Task SetAsync(string cacheKey, object cacheValue, TimeSpan TimeToLive)
        {
            var value = JsonSerializer.Serialize(cacheValue);
          await _cacheRepository.SetAsync(cacheKey, value, TimeToLive);
        }
    }
}
