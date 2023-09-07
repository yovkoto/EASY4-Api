namespace Light.Easy.Gateway.Api.Controllers.Internal
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Mvc;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Web.Log.Domain.Models;
    using Light.Easy.Domain.Shared.Extensions;
    using System.Threading.Tasks;
    using Newtonsoft.Json;

    [ApiController]
    [Route("internal/[controller]")]
    [AllowAnonymous]
    public class LogController : EasyBaseController
    {
        private readonly ILogger<LogController> logger;
        private readonly IBus bus;

        public LogController(
            ILogger<LogController> logger,
            IBus bus)
        {
            this.logger = logger;
            this.bus = bus;
        }

        [HttpPost("[action]")]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Monitoring(OperationContextTyped<MonitoringModel> context)
        {
            this.logger.LogDebug($"Monitoring: {JsonConvert.SerializeObject(context.GetModel())}");

            await this.bus.Publish<MonitoringModel>(context.GetModel());

            return this.Ok();
        }
    }
}
