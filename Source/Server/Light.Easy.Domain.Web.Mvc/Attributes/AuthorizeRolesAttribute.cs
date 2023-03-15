namespace Light.Easy.Domain.Web.Attributes
{
    using Microsoft.AspNetCore.Authorization;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AuthorizeRolesAttribute : AuthorizeAttribute
    {
        public AuthorizeRolesAttribute(params string[] roles) : base()
        {
            Roles = string.Join(",", roles);
        }

        //public AuthorizeRolesAttribute(string policy, params string[] roles) : base()
        //{
        //    Policy = policy;
        //    Roles = string.Join(",", roles);
        //}
    }
}
