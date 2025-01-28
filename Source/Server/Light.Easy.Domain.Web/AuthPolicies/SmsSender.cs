namespace Light.Easy.Domain.Web.AuthPolicies
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;

    public class SmsSenderAuthorizationHandler : AuthorizationHandler<SmsSenderRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, SmsSenderRequirement requirement)
        {
            foreach (string allowedClientId in requirement.ClientIds)
            {
                if (context.User.HasClaim("aud", allowedClientId))
                {
                    context.Succeed(requirement);

                    return Task.CompletedTask; // no need to check further => the roles
                }
            }

            foreach (string allowedRole in requirement.RoleNames)
            {
                // Validate that the user has a role same as the requirement
                if (context.User.IsInRole(allowedRole))
                {
                    // Mark the requirement as satisfied
                    context.Succeed(requirement);
                    return Task.CompletedTask; // no need to check further
                }
            }

            return Task.CompletedTask;
        }
    }

    public class SmsSenderRequirement : IAuthorizationRequirement
    {
        public SmsSenderRequirement(string[] clientIds, string[] roleNames)
        {
            this.ClientIds = clientIds;

            this.RoleNames = roleNames;

            if (this.ClientIds == null)
            {
                this.ClientIds = new string[0];
            }

            if (this.RoleNames == null)
            {
                this.RoleNames = new string[0];
            }
        }

        public string[] ClientIds { get; private set; }

        public string[] RoleNames { get; set; }
    }
}
