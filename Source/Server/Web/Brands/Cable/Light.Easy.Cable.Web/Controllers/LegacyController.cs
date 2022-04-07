namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System;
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

        [HttpGet("[action]")] ///legacy/serviceaddresses/{processIdGuid}
        public async Task<ActionResult> ServiceAddresses([FromQuery] Easy.Domain.Shared.Models.Address model)
        {
            var client = this.bus.CreateRequestClient<IServicesAddressRequest>();

            var processId = Guid.NewGuid();

            using var request = client.Create(new
            {
                CorellationId = processId,
                OperationContext = new OperationContextTyped<Easy.Domain.Shared.Models.Address>()
                {
                    Id = processId,
                    Data = new OperationData()
                    {
                        Authorization = Request.Headers["Authorization"]
                    },
                    model = model
                }
            });

            Response<IServicesAddressResponse> addrResponse = await request.GetResponse<IServicesAddressResponse>();

            return Ok(new {
                serviceAddresses = addrResponse.Message.ServiceAddresses
            });
        }

        /*
        [HttpGet("[action]")]
        public async Task<IActionResult> Availability([FromQuery] string adressId)
        {
            var res = this.cableService.(new OperationContext());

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
        */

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
