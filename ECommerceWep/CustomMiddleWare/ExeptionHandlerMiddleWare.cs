using Azure;
using ECommercee.Service.Exeptions;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceWep.CustomMiddleWare
{
    public class ExeptionHandlerMiddleWare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;

        public ExeptionHandlerMiddleWare( RequestDelegate next,ILogger<ExeptionHandlerMiddleWare> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
                if (context.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    var response = new ProblemDetails()
                    {
                        Title = "Error while processing http request - EndPoint not found",
                        Detail = $"EndPoint{context.Request.Path} - Not found",
                        Status = StatusCodes.Status404NotFound,
                        Instance = context.Request.Path
                    };
                    await context .Response.WriteAsJsonAsync(response);
                }
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex,"Something went wrong");
                var problem = new ProblemDetails()
                {
                    Title = "Error while processing http request",
                    Detail =$"{ex.Message}",
                    Instance = context.Request.Path,

                    Status = ex switch
                    {
                        NotFoundExeption=> StatusCodes.Status404NotFound,
                        _=>StatusCodes.Status500InternalServerError
                    }
                };
                context.Response.StatusCode = problem.Status.Value;
                await context.Response.WriteAsJsonAsync(problem);
            }
        }
    }
}
