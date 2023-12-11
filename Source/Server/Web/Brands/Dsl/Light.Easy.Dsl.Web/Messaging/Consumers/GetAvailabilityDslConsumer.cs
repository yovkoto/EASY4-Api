namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class GetAvailabilityDslConsumer : IConsumer<DslAvailabilityRequestSAGA>
    {
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly IMongoService mongo;
        private readonly IDslService service;

        public GetAvailabilityDslConsumer(IBus bus, ICache cache, IMongoService mongoService, IDslService dslService)
        {
            this.bus = bus;
            this.cache = cache;
            this.mongo = mongoService;
            this.service = dslService;
        }

        public async Task Consume(ConsumeContext<DslAvailabilityRequestSAGA> context)
        {
            //using (var ctx = new EasyOperationService(this.mongo, EasyOperationService.Wrap(context.Unwrap(), new OperationReaction
            //{
            //    Type = EOperationResponse.Bus,
            //    TypeConsumer = typeof(EposDslCacheItem).GetShortTypeName(),
            //    Url = "queue:" + typeof(EposResponseConsumer).FullName
            //})))
            //{
            //    ctx.Current.Model = EasyProcessService.CreateLogin(ctx.Current);

            //    await this.bus.Publish<EposRequestItem>(await this.service.GetModelAsync(ctx));

            //}
        }
    }
}
