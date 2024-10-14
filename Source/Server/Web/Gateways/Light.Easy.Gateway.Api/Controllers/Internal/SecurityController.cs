namespace Light.Easy.Gateway.Api.Controllers.Internal
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Mvc;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    [ApiController]
    [Route("internal/[controller]")]
    [AllowAnonymous]
    public class SecurityController : EasyBaseController
    {
        private readonly ILogger<SecurityController> logger;
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly ISecurityHelper securityHelper;

        public SecurityController(
            ILogger<SecurityController> logger,
            IBus bus,
            ICache cache)
        {
            this.logger = logger;
            this.cache = cache;
            this.bus = bus;
            this.securityHelper = SecurityHelper.CreateInstance();
        }

        [HttpGet("[action]")]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<ActionResult> RefreshToken()
        {
            this.logger.LogDebug($"RefreshToken");

            this.securityHelper.Auto(Constants.Users.UserSystem);

            return new JsonResult(new { ok = true });
        }
    }
}
