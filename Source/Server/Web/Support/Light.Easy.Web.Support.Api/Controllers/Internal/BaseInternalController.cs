namespace Light.Easy.Web.Support.Api.Controllers.Internal
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Base controller for all internal controllers e.g. the context accessing any point should be in the PortalAdministrator Role.
    /// </summary>
    [Route("internal/tm/[controller]/[action]")]
    [AuthorizeRoles(Roles = Roles.PortalAdministrator)]
    public class BaseInternalController : EasyBaseController
    {
        public BaseInternalController()
            : base()
        {
        }
    }
}
