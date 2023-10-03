namespace Light.Easy.Domain.Web.Filters
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils.Password.Policy;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;

    public class ModelValidationFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var m = this.GetModelDeep(context);

            if (m == null || (m != null && !(m is IAutoValidate)))
            {
                return;
            }

            this.AutoValidate(context, m);

            if (!context.ModelState.IsValid)
            {
                var validationErrorsPlain = context.ModelState.Values
                    .SelectMany(x => x.Errors)
                    .Select(x => x.ErrorMessage.ToString())
                    .ToList();

                var validationErrors = new List<string>();

                for (int i = 0; i < validationErrorsPlain.Count; i++)
                {
                    var subErrors = validationErrorsPlain[i].Split(PasswordPolicies.SubErrorSeparator);
                    if (subErrors.Count() == 1)
                    {
                        validationErrors.Add(validationErrorsPlain[i]);
                    }
                    else
                    {
                        foreach (var subError in subErrors)
                        {
                            validationErrors.Add(subError);
                        }
                    }
                }

                var error = new ApiError
                {
                    Status = (int)HttpStatusCode.BadRequest,
                    Detail = new ApiErrorDetail
                    {
                        Code = Constants.ErrorCodes.Internal.ValidationError,
                    },
                    ValidationErrors = validationErrors,
                };

                context.Result = new BadRequestObjectResult(error);
            }
        }

        private void AutoValidate(ActionExecutingContext context, object m)
        {
            if (context == null)
            {
                return;
            }

            if (m is IAutoValidate && context.Controller is EasyBaseController)
            {
                ((EasyBaseController)context.Controller).TryValidateObject(m);
            }
        }

        private object GetModelDeep(ActionExecutingContext context)
        {
            if (context.ActionArguments != null)
            {
                if (context.ActionArguments.ContainsKey(Constants.Mvc.Model))
                {
                    return context.ActionArguments[Constants.Mvc.Model];
                }
                else if (context.ActionArguments.ContainsKey(Constants.Mvc.Context))
                {
                    var o = context.ActionArguments[Constants.Mvc.Context];

                    if (o != null && o is Security.IOperationContextTyped)
                    {
                        return (o as Security.IOperationContextTyped).Extract(context.HttpContext);
                    }
                }
                else if (context.ActionArguments.ContainsKey(Constants.Mvc.Context))
                {
                    var o = context.ActionArguments[Constants.Mvc.Context];

                    if (o != null && o is Security.IOperationContext)
                    {
                        return (o as Security.OperationContext).Model;
                    }
                }
            }

            return null;
        }
    }
}
