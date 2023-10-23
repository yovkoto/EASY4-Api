#if DEBUG
namespace Light.Easy.Dsl.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class CustomerController : ControllerBase
    {
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly IMongoService mongo;
        private readonly IDslService service;

        public CustomerController(
            IBus bus,
            ICache cache,
            IMongoService mongo,
            IDslService service)
        {
            this.bus = bus;
            this.cache = cache;
            this.mongo = mongo;
            this.service = service;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(OperationContextTyped<CustomerLogin> context)
        {
            using (var ctx = new EasyOperationService(this.mongo, EasyOperationService.Wrap(context, new OperationReaction
            {
                Type = EOperationResponse.Callback,
                Url = NetPath.Combine(ContainerContext.Current.Url, "customer/callback")
            })))
            {
                using (var proc = new EasyProcessService(this.mongo, this.cache, EasyProcessService.CreateLogin(ctx.Current.Child)))
                {
                    await this.bus.Publish(await proc.GetModelAsync());
                    //var requestClient = this.bus.CreateRequestClient<EposCacheItem>();

                    //var response = await requestClient.GetResponse<ProcessDTO>(context, default, RequestTimeout.None);
                }
            }

            return null;
        }

        [HttpPost("callback")]
        public async Task<IActionResult> Callback(OperationContextTyped<ProcessDTO> context)
        {
            return null;
        }
    }
}
#endif