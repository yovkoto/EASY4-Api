namespace Light.Easy.Domain.Web.Mvc.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Models.Info;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class ContainerController : EasyBaseController
    {
        [HttpGet("[action]")]
        [Authorize(AuthenticationSchemes = "Bearer,jwtoidc", Roles = Roles.PortalAdministrator)]
        public IActionResult Version()
        {
            return Ok(ContainerInfo.Get());
        }

        [HttpGet("[action]")]
        public IActionResult Context()
        {
            return Ok(ContainerContext.Current);
        }
    }
}
