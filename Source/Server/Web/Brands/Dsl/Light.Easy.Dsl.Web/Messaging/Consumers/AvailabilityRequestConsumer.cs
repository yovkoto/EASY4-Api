namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Messaging.Tools;
    using Light.Easy.Domain.Common;

    public class AvailabilityRequestConsumer : IConsumer<AvailabilityRequest>
    {
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly IMongoService mongo;
        private readonly IDslService service;

        public AvailabilityRequestConsumer(
            IBus bus,
            ICache cache,
            IMongoService mongoService,
            IDslService dslService)
        {
            this.bus = bus;
            this.cache = cache;
            this.mongo = mongoService;
            this.service = dslService;
        }

        public async Task Consume(ConsumeContext<AvailabilityRequest> context)
        {
            // load operation by id.
            var parent = EasyOperationService.FromDatabase(this.mongo, context.Message.OperationId);

            using (var ctx = new EasyOperationService(this.mongo, EasyOperationService.Wrap(parent.Current, parent.Current.Reaction)))
            {
                ctx.Current.Model = EasyProcessService.CreateAvailability(ctx.Current);

                await this.bus.Publish<EposRequestItem>(await this.service.GetModelAsync(EEposRequestType.DslAvailability, ctx));
            }
        }
    }
}
