namespace Light.Easy.Web.EPM.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]/[action]")]
    public class RvnController : EasyBaseController
    {
        private readonly IRvnService rvnService;

        public RvnController(IRvnService rvnService)
        {
            this.rvnService = rvnService;
        }

        [HttpGet]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Export()
        {
            return this.Ok(await this.rvnService.GetData());
        }
    }
}
