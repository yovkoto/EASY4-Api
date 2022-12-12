namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Linq;
    using System.Threading.Tasks;
    using System;
    using System.Collections.Generic;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = "SmsSenderPolicy")]
    public class BridgeController : ControllerBase
    {
        private readonly IBridgeService bridgeService;
        private readonly IBus bus;
        public BridgeController(IBridgeService bridgeService,
            IBus bus)
        {
            this.bridgeService = bridgeService;
            this.bus = bus;
        }

        [HttpPost("[action]")]
        public IActionResult Send([FromBody] OperationContextTyped<Bridges> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);
            var resp = this.bridgeService.Send(context.Unwrap());
            if (resp.Count() == 1)
            {
                if (resp.First().Error)
                {
                    return StatusCode(resp.First().Status, resp.First());
                }
            }
            return Ok(resp);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Sms(Sms message)
        {
            var client = this.bus.CreateRequestClient<IBridgeSmsRequest>();

            using (var request = client.Create(new
            {
                CorrelationId = Guid.NewGuid(),
                Model = new List<Sms> { message }
            }))
            {
                var response = await request.GetResponse<IBridgeSmsResponse>();

                if (response.Message.Response.Count() == 1)
                {
                    if (response.Message.Response.First().Error)
                    {
                        return StatusCode(response.Message.Response.First().Status, response.Message.Response.First());
                    }
                }
                return Ok(response.Message.Response);
            }
            //OperationContextTyped<Bridges> context = new OperationContextTyped<Bridges>()
            //{
            //    Principal = EasyPrincipal.FromContext(HttpContext),
            //    Model = new Bridges()
            //    {
            //        Messages = new System.Collections.Generic.List<object>() { message }
            //    }
            //};

            //var resp = this.bridgeService.Send(context);

            //if (resp.Count() == 1)
            //{
            //    if (resp.First().Error)
            //    {
            //        return StatusCode(resp.First().Status, resp.First());
            //    }
            //}
            //return Ok(resp);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Email(Email message)
        {
            OperationContextTyped<Bridges> context = new OperationContextTyped<Bridges>()
            {
                Principal = EasyPrincipal.FromContext(HttpContext),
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
                    return StatusCode(resp.First().Status, resp.First());
                }
            }

            return Ok(resp);
        }


        [HttpPost("[action]")]
        [ApiExplorerSettings(IgnoreApi = true)] // hide the action - not visible for multiple parallel smes
        public async Task<IActionResult> SendAsyncParallel([FromBody] OperationContextTyped<Bridges> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);
            var resp = await this.bridgeService.SendAsyncParallel(context.Unwrap());
            return Ok(resp);
        }
    }
}
