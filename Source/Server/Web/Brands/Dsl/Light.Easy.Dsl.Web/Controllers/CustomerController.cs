#if DEBUG
namespace Light.Easy.Dsl.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.Web.Messaging.Consumers;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Domain.Common.Extensions;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Light.Easy.Essentials.Epos.Domain.Shared;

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
            using (var ctx = new EasyOperationService(this.mongo, EasyOperationService.Wrap(context.Unwrap(), new OperationReaction
            {
                //Type = EOperationResponse.Callback,
                //Url = NetPath.Combine(ContainerContext.Current.Url, "customer/callback")
                Type = EOperationResponse.Bus,
                TypeConsumer = typeof(EposDslCacheItem).GetShortTypeName(),
                Url = "queue:" + typeof(EposResponseConsumer).FullName
            })))
            {
                ctx.Current.Model = EasyProcessService.CreateLogin(ctx.Current);
                //using (var proc = new EasyProcessService(this.mongo, this.cache, EasyProcessService.CreateLogin(ctx.Current)))
                //{
                    await this.bus.Publish<EposRequestItem>(await this.service.GetModelAsync(ctx));
                //}

                /*
                var data = await this.service.GetModelAsync(ctx);
                var requestClient = this.bus.CreateRequestClient<EposRequest>();
                var response = await requestClient.GetResponse<EposResponse>(data, default, RequestTimeout.None);
                return this.Ok(response.Message);
                */

                return Ok();
            }
        }

        [HttpPost("callback")]
        public async Task<IActionResult> Callback(OperationContextTyped<ProcessDTO> context)
        {
            return null;
        }
    }
}
#endif