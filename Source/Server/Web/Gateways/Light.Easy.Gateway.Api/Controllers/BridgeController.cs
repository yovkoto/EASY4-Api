namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.SmsSender)]

    // 2023-03-31 sm -> security deactivated
    // [AllowAnonymous]
    public class BridgeController : ControllerBase
    {
        private readonly IBridgeService bridgeService;
        private readonly IBus bus;
        private readonly ILogger<BridgeController> logger;

        public BridgeController(
            IBridgeService bridgeService,
            IBus bus,
            ILogger<BridgeController> logger)
        {
            this.bridgeService = bridgeService;
            this.bus = bus;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public IActionResult Send([FromBody] OperationContextTyped<Bridges> context)
        {
            return null;
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);
            var resp = this.bridgeService.Send(context.Unwrap());
            if (resp.Count() == 1)
            {
                if (resp.First().Error)
                {
                    return this.StatusCode(resp.First().Status, resp.First());
                }
            }

            return this.Ok(resp);
        }

        [HttpPost("[action]")]

        // [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Sms(Sms model)
        {
            var client = this.bus.CreateRequestClient<IBridgeSmsRequest>();

            // 2023-03-15 log for temo
            this.logger.LogInformation("Send sms: " + JsonConvert.SerializeObject(model));

            using (var request = client.Create(new
            {
                CorrelationId = Guid.NewGuid(),
                Model = new List<Sms> { model }
            }))
            {
                var response = await request.GetResponse<IBridgeResponse>();

                if (response.Message.Response.Count() == 1)
                {
                    if (response.Message.Response.First().Error)
                    {
                        return this.StatusCode(response.Message.Response.First().Status, response.Message.Response.First());
                    }
                }

                return this.Ok(response.Message.Response);
            }
        }

        [HttpPost("[action]")]

        // [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Email(Email message)
        {
            // 2023-03-15 log for temo
            this.logger.LogInformation("Send email: " + JsonConvert.SerializeObject(message));

            OperationContextTyped<Bridges> context = new OperationContextTyped<Bridges>()
            {
                Principal = EasyPrincipal.FromContext(this.HttpContext),
                Model = new Bridges()
                {
                    Messages = new System.Collections.Generic.List<object>() { message }
                }
            };

            var resp = this.bridgeService.Send(context);

            if (resp.Count() == 1)
            {
                if (resp.First().Error)
                {
                    return this.StatusCode(resp.First().Status, resp.First());
                }
            }

            return this.Ok(resp);
        }

        [HttpPost("[action]")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> SendAsyncParallel([FromBody] OperationContextTyped<Bridges> context)
        {
            return null;
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);
            var resp = await this.bridgeService.SendAsyncParallel(context.Unwrap());
            return this.Ok(resp);
        }
    }
}
