using Microsoft.AspNetCore.Mvc;

namespace ECommerceWep.Factory
{
    public static  class ApiResponseFactory
    {
        public static IActionResult GenerateApiValidateReponse(ActionContext actionContext)
        {

            var Error = actionContext.ModelState
                .Where(entry => entry.Value.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value.Errors.Select(error => error.ErrorMessage).ToArray()
                );
            var problem = new ProblemDetails()
            {
                Title= "Validation Error",
                Detail= "One Or More Validation Error",
                Status= StatusCodes.Status400BadRequest,
                Extensions = { { "Error", Error} }
            };
            return new BadRequestObjectResult(problem);
        }
    }
}
