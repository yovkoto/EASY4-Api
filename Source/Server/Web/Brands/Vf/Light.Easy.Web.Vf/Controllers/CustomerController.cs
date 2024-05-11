#if DEBUG
namespace Light.Easy.Vf.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Dsl.Web.Messaging.Consumers;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Vf.BusinessLogic.Abstractions;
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
        private readonly IVfService service;

        public CustomerController(
            IBus bus,
            ICache cache,
            IMongoService mongo,
            IVfService service)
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
                // Type = EOperationResponse.Callback,
                // Url = NetPath.Combine(ContainerContext.Current.Url, "customer/callback")
                Type = EOperationResponse.Bus,
                TypeConsumer = typeof(EposVfCacheItem).GetShortTypeName(),
                Url = Constants.Parameters.QueueColon + typeof(EposResponseConsumer).FullName
            })))
            {
                ctx.Current.Model = EasyProcessService.CreateLogin(ctx.Current);

                await this.bus.Publish<EposRequestItem>(await this.service.GetModelAsync(ctx));

                return this.Ok();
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