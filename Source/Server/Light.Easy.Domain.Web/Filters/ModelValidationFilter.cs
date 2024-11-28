namespace Light.Easy.Domain.Web.Filters
{
    using System;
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
                        string sanitizedErr = this.Sanitize(validationErrorsPlain[i]);
                        validationErrors.Add(sanitizedErr);
                    }
                    else
                    {
                        foreach (var subError in subErrors)
                        {
                            string sanitizedErr = this.Sanitize(subError);
                            validationErrors.Add(sanitizedErr);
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

                // g.p. This model is ApiReponse but as an anonymous object because otherwise we need to reference Light.Easy.Brand
                var apiResponse = new
                {
                    Ok = false,
                    Error = error,
                    Data = error,
                };

                context.Result = new BadRequestObjectResult(apiResponse);
            }

            var m = this.GetModelDeep(context);

            if (m == null || (m != null && !(m is IAutoValidate)))
            {
                return;
            }

            this.AutoValidate(context, m);
        }

        // kp: fixed https://lightds.atlassian.net/browse/LDEV-1401
        private string Sanitize(string v)
        {
            if (v.Contains("Cannot deserialize"))
            {
                return string.Empty;
            }

            return v;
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

                    if (o != null)
                    {
                        if (o is Security.IOperationContextTyped)
                        {
                            return (o as Security.IOperationContextTyped).Extract(context.HttpContext);
                        }
                        else if (o is Security.IOperationContext)
                        {
                            return (o as Security.OperationContext).Model;
                        }
                    }
                }
            }

            return null;
        }
    }
}
