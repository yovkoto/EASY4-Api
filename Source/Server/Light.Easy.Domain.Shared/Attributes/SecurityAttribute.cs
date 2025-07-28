namespace Light.Easy.Domain.Security
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using System;
    using System.Linq;
    using System.Net;
    using static Light.Easy.Domain.Common.Constants;

    public class SecurityAttribute : TypeFilterAttribute
    {
        public SecurityAttribute(string rule, ESecurityType type)
            : base(typeof(SecurityFilter))
        {
            this.Arguments = new object[] { new SecurityRuleIp() { Key = rule } };
        }
    }

    public enum ESecurityType
    {
        undefined = 0,
        valdiateIp = 1
    }

    public class SecurityFilter : IAuthorizationFilter
    {
        private SecurityRuleIp iprule;

        public SecurityFilter(object data)
        {
            if (data.GetType() == typeof(SecurityRuleIp))
            {
                this.iprule = data as SecurityRuleIp;
            }
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (this.iprule != null)
            {
                this.AuthorizeIp(context);
            }
        }

        private void AuthorizeIp(AuthorizationFilterContext context)
        {
            var ip = this.GetIPAddress(context.HttpContext).Normalize();

            var rule = ContainerContext.Current.Configuration.Security != null && ContainerContext.Current.Configuration.Security.IpRules != null
                ? ContainerContext.Current.Configuration.Security.IpRules.Where(x => x.Key.ToLower() == this.iprule.Key.ToLower()).FirstOrDefault()
                : null;

            if (rule == null || !rule.Validate(ip))
            {
                context.Result = new CustomUnauthorizedResult("Access denied for " + ip, System.Net.HttpStatusCode.Forbidden); // new ForbidResult();
            }
        }

        private IPAddress GetIPAddress(HttpContext context)
        {
            if (!string.IsNullOrEmpty(context.Request.Headers["X-Forwarded-For"]))
            {
                return IPAddress.Parse(context.Request.Headers["X-Forwarded-For"]);
            }

            return context.Connection?.RemoteIpAddress;
        }

        public class CustomUnauthorizedResult : JsonResult
        {
            public CustomUnauthorizedResult(string message, System.Net.HttpStatusCode statusCode)
                : base(new Light.Easy.Domain.Common.Models.ApiError()
                {
                    Status = (int)statusCode,
                    Title = message,
                    Detail = new Common.Models.ApiErrorDetail()
                    {
                        Code = ErrorCodes.Security.IpRulesValidation
                    }
                })
            {
                this.StatusCode = (int)statusCode;
            }
        }
    }
}
