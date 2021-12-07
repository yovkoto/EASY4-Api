namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;


    [Route("[controller]")]
    public class LegacyController : ApiController
    {
        private readonly ICableService cableService;
        private readonly IBus bus;

        public LegacyController(ICableService cableService, IBus bus)
        {
            this.cableService = cableService;
            this.bus = bus;
        }

        [HttpGet("[action]/{processId}")] ///legacy/serviceaddresses/{processIdGuid}
        public async Task<ActionResult> ServiceAddresses([FromRoute] Guid processId, [FromQuery] Easy.Domain.Shared.Models.Address model)
        {
            var client = this.bus.CreateRequestClient<IServicesAddressRequest>();

            using var request = client.Create(new
            {
                CorrelationId = processId,
                OperationContext = new OperationContextTyped<Easy.Domain.Shared.Models.Address>()
                {
                    Id = processId,
                    Data = new OperationData()
                    {
                        Authorization = Request.Headers["Authorization"]
                    },
                    //Model = model,
                    model = model
                }
            });

            Response<IServicesAddressResponse> addrResponse = await request.GetResponse<IServicesAddressResponse>();

            return Ok(addrResponse.Message.ServiceAddresses);
        }

        [HttpGet("[action]")] ///legacy/portfolio
        public ActionResult Portfolio()
        {
            var res = this.cableService.GetPortfolio(new OperationContext());

            if (res == null)
            {
                return BadRequest(); // Here is one return type
            }
            if (res.Error?.ApiError != null)
            {
                return StatusCode((int)res.Error.HttpStatus, res.Error.ApiError);
            }
            return Ok(res.portfolio.cable);

        }

        [HttpGet("[action]")] ///legacy/marketability
        public object Marketability([FromQuery] Address model)
        {
            var res = this.cableService.GetMarketability(new OperationContext()
            {
                Model = model
            });

            if (res == null)
            {
                return BadRequest(); // Here is one return type
            }
            if (res.Error?.ApiError != null)
            {
                return StatusCode((int)res.Error.HttpStatus, res.Error.ApiError);
            }
            return Ok(res);
        }
    }
}
