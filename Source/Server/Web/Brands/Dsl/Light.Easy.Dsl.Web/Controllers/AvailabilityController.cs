#if DEBUG
namespace Light.Easy.Dsl.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.Web.Messaging.Consumers;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    // 2024-05-09 sm: no direct brand availability - all through the gate.
    //[ApiController]
    //[Route("[controller]")]
    //[Authorize(Policy = Policies.Authenticated)]
    //public class AvailabilityController : EasyBaseController
    //{
    //    private readonly IBus bus;
    //    private readonly ICache cache;
    //    private readonly IMongoService mongo;
    //    private readonly IDslService service;

    //    public AvailabilityController(
    //        IBus bus,
    //        ICache cache,
    //        IMongoService mongo,
    //        IDslService service)
    //    {
    //        this.bus = bus;
    //        this.cache = cache;
    //        this.mongo = mongo;
    //        this.service = service;
    //    }

    //    [HttpPost("check")]
    //    public async Task<IActionResult> GetAvailability(OperationContextTyped<Address> context)
    //    {
    //        using (var ctx = new EasyOperationService(this.mongo, EasyOperationService.Wrap(context.Unwrap(), new OperationReaction
    //        {
    //            Type = EOperationResponse.Bus,
    //            TypeConsumer = typeof(EposDslCacheItem).GetShortTypeName(),
    //            Url = "queue:" + typeof(EposResponseConsumer).FullName
    //        })))
    //        {
    //            ctx.Current.Model = EasyProcessService.CreateAvailability(ctx.Current);

    //            await this.bus.Publish<EposRequestItem>(await this.service.GetModelAsync(EEposRequestType.DslAvailability, ctx));

    //            return Ok();
    //        }
    //    }

    //    [HttpPost("callback")]
    //    public async Task<IActionResult> Callback(OperationContextTyped<ProcessDTO> context)
    //    {
    //        return null;
    //    }
    //}
}
#endif