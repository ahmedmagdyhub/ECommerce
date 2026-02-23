using ECommercee.ServiceAbstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _Durationminutes;
        public RedisCacheAttribute(int durationmin =5)
        {
             _Durationminutes = durationmin;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cacheservice = context.HttpContext.RequestServices.GetRequiredService<IcacheService>();
            var cachekey= CreateCacheKey(context.HttpContext.Request);
            var cachevalue= await cacheservice.getAsync(cachekey);
            if (cachevalue is not null)
            {
                context.Result = new ContentResult
                {
                    Content = cachevalue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            var EXecutedcontext = await next.Invoke();
            if (EXecutedcontext.Result is OkObjectResult result)
            {
                await cacheservice.setAsync(cachekey, result.Value, TimeSpan.FromMinutes(_Durationminutes));
            }
        }
        private string CreateCacheKey (HttpRequest request)
        {
            StringBuilder key = new StringBuilder ();
            key.Append(request.Path);
            foreach (var item in request.Query.OrderBy(x => x.Key))
            
             key.Append($"{item.Key}-{item.Value}");
                return key.ToString (); 
            
        }
    }
}
