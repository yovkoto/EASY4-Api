namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;


    [Route("[controller]")]
    public class LegacyController : EasyBaseController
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

        [HttpGet("availability/{addressId}")]
        public async Task<IActionResult> Availability(string addressId) //[FromBody] string value)
        {
            return await EasyWrapper<LegacyResult>.RunAutoAsync<LegacyResult, OperationContext>(async () =>
            {
                OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    c.Model = new AvailabilityGetRequest(addressId)
                    {
                        Operation = c
                    };
                });

                return this.cableService.GetAvailability(oc);
            }, null);
        }

        [HttpPut("availability/{addressId}")]
        public async Task<IActionResult> AvailabilityPut(string addressId) //[FromBody] string value)
        {
            return await EasyWrapper<LegacyResult>.RunAutoAsync<LegacyResult, OperationContext>(async () =>
            {
                var data = await this.GetBodyAsync();
                OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    c.Model = new AvailabilityPutRequest(addressId)
                    {
                        Data = data,
                        Operation = c
                    };
                });

                return this.cableService.PutAvailability(oc);
            }, null);
        }

        [HttpPost("[action]")] ///legacy/marketability
        public async Task<IActionResult> Marketability(OperationContextTyped<MarketabilityRequestContext> context)
        {
            //var res = this.cableService.GetMarketability(new OperationContext()
            //{
            //    Model = model
            //});

            //if (res == null)
            //{
            //    return BadRequest(); 
            //}
            //if (res.Error?.ApiError != null)
            //{
            //    return StatusCode((int)res.Error.HttpStatus, res.Error.ApiError);
            //}
            //return Ok(res);

            return await EasyWrapper<MarketablityResponseRaw>.RunAutoAsync<MarketablityResponseRaw, object>(async () =>
            {
                return await (this.cableService).GetMarketability(context.Unwrap(HttpContext));
            },
           null, null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetOrderState(OperationContextTyped<OrderStateModel> context)
        {
            return await EasyWrapper<OrderStateResponseRaw>.RunAutoAsync<OrderStateResponseRaw, object>(async () =>
            {
                return await (this.cableService).GetOrderState(context.Unwrap(HttpContext));
            },
           null, null);
        }
    }
}
