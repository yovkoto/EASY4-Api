namespace Light.Easy.Domain.Shared.Attributes
{
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.Extensions.Hosting;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class EnvironmentFilter : IActionFilter
    {
        private readonly IHostEnvironment env;
        private readonly string[] allowedEnvironments;

        public EnvironmentFilter(IHostEnvironment env, string[] allowedEnvironments)
        {
            this.env = env;
            this.allowedEnvironments = allowedEnvironments;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (this.env.IsDevelopment())
            {
                return;
            }

            if (!this.allowedEnvironments.Contains(this.env.EnvironmentName, StringComparer.OrdinalIgnoreCase))
            {
                throw new EasyException(
                    ErrorCodes.App.UnsupportedEnvironment,
                    $"This action is only allowed in the following environments: {string.Join(", ", this.allowedEnvironments)}. Current environment is '{this.env.EnvironmentName}'.");
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // No-op
        }
    }

    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class EnvironmentRestrictionAttribute : TypeFilterAttribute
    {
        public EnvironmentRestrictionAttribute(params string[] environments)
            : base(typeof(EnvironmentFilter))
        {
            this.Arguments = new object[] { environments };
        }
    }
}
