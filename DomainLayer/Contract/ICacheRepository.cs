using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contract
{
    public interface ICacheRepository
    {
        //Set

        Task SetAsync(string cacheKey , string cacheValue , TimeSpan timeToLive);

        //Get
        Task<string?> GetAsync(string cacheKey);
    }
}
