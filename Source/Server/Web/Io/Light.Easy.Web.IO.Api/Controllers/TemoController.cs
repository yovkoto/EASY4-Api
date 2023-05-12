namespace Light.Easy.Web.IO.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.IO.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    [Route("[controller]/[action]")]
    public class TemoController : EasyBaseController
    {
        private readonly ILogger<TemoController> logger;
        private readonly ITemoService temoService;

        public TemoController(ILogger<TemoController> logger,
            ITemoService temoService) : base()
        {
            this.logger = logger;
            this.temoService = temoService;
        }

        [HttpPost]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Import([FromForm] IFormFile file)
        {
            return Ok(temoService.ImportUctDialer(this.GetFileContent(file)));
        }

        [HttpGet]
        [Route("~/[controller]/[action]/{id}")]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Temo.Dealer, Roles.E3User)]
        public async Task<IActionResult> UctDialer(string id) => Ok(await temoService.Find(id));
    }
}
