namespace Light.Easy.Domain.Web.AuthPolicies
{
    using Microsoft.AspNetCore.Authorization;
    using System.Threading.Tasks;

    // A handler that can determine whether a MaximumOfficeNumberRequirement is satisfied
    internal class SmsSenderAuthorizationHandler : AuthorizationHandler<SmsSenderRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, SmsSenderRequirement requirement)
        {
            // Validate that the clientId from the claim is the same as the requirement
            if (context.User.HasClaim("aud", requirement.ClientId))
            {
                // Mark the requirement as satisfied
                context.Succeed(requirement);
            }

            // Validate that the user has a role same as the requirement
            if (context.User.IsInRole(requirement.RoleName))
            {
                // Mark the requirement as satisfied
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }

    internal class SmsSenderRequirement : IAuthorizationRequirement
    {
        public SmsSenderRequirement(string clientId, string roleName)
        {
            ClientId = clientId;
            RoleName = roleName;
        }

        public string ClientId { get; private set; }
        public string RoleName { get; set; }
    }
}
