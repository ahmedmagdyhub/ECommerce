using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.ServiceAbstraction
{
    public  interface IcacheService 
    {
        Task<string?> getAsync(string key);
        Task setAsync(string cachekey, object cachevalue,TimeSpan time);
    }
}
