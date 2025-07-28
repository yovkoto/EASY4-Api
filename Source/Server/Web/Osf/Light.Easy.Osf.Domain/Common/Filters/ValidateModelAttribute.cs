namespace Light.Easy.Osf.Domain.Common.Filters
{
    using Light.Easy.Domain.Common.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using System;
    using System.Linq;
    using System.Net;

    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                string validError = nameof(validError);
                string messages = string.Join("; ", context.ModelState.Values
                                        .SelectMany(x => x.Errors)
                                        .Select(x => x.ErrorMessage));
                var err = new ApiError()
                {
                    Detail = new ApiErrorDetail()
                    {
                        Text = messages,
                    },
                    Status = Convert.ToInt32(HttpStatusCode.BadRequest)
                };
                context.HttpContext.Items.Add(validError, messages);
                context.Result = new BadRequestObjectResult(err);
            }
        }
    }
}
