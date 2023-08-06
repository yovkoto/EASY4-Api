namespace Light.Easy.Domain.Web.Attributes
{
    using Microsoft.AspNetCore.Authorization;

    public class AuthorizeRolesAttribute : AuthorizeAttribute
    {
        public AuthorizeRolesAttribute(params string[] roles)
            : base()
        {
            this.Roles = string.Join(",", roles);
        }

        // public AuthorizeRolesAttribute(string policy, params string[] roles) : base()
        // {
        //    Policy = policy;
        //    Roles = string.Join(",", roles);
        // }
    }
}
