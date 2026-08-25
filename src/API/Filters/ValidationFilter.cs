using Microsoft.AspNetCore.Mvc.Filters;
using ProductsApi.Domain.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace ProductsApi.API.Filters
{
    public class ValidationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                throw new ValidationAppException(errors);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
