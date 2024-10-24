namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]/[action]")]
    public class RvnController : EasyBaseController
    {
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public IActionResult Export()
        {
            return Ok();
        }
    }
}
