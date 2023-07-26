namespace Light.Easy.Domain.Web.Utils
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    public class ClientIpRequirement : IAuthorizationRequirement
    {
    }

    public class ClientIpRequirementHandler : AuthorizationHandler<ClientIpRequirement>
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IConfiguration configuration;

        public ClientIpRequirementHandler(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.configuration = configuration;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ClientIpRequirement requirement)
        {
            HashSet<string> allowedIps = new HashSet<string>(this.configuration.GetValue<string>("Easy:Auth:AllowedIps").Split(new char[] { ';' }));
            if (allowedIps.Count > 0 && allowedIps.Contains(this.httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString()))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }

    }
}
