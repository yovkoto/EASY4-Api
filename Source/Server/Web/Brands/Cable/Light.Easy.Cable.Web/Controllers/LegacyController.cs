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

        [HttpPost("[action]")] // POST: Legacy/Orders
        public async Task<ActionResult> Orders([FromBody] OperationContextTyped<ProcessDTO> model)
        {

            //model.Data = new OperationData() { Authorization = Request.Headers["Authorization"] };

            var client = this.bus.CreateRequestClient<IOrdersRequestMessage>();
            using var request = client.Create(new
            {
                CorrelationId = model.Id,
                OperationContext = model
            });

            Response<IOrdersResponseMessage> odersResponse = await request.GetResponse<IOrdersResponseMessage>();
            return Ok(odersResponse.Message);
        }

        [HttpPost("[action]")] // POST: Legacy/ServiceAddresses
        public async Task<ActionResult> ServiceAddresses(OperationContextTyped<Easy.Domain.Shared.Models.Address> model)
        {
            model.Data = new OperationData() { Authorization = Request.Headers["Authorization"] };

            var client = this.bus.CreateRequestClient<IServicesAddressRequest>();
            using var request = client.Create(new
            {
                CorrelationId = model.Id,
                OperationContext = model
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
