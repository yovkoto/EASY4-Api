namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Messaging.Tools;
    using Light.Easy.Essentials.Epos.BusinessLogic;

    public class AvailabilityRequestConsumer : EposRequestConsumerBase<AvailabilityRequestHook>, IConsumer<AvailabilityRequestHook>
    {
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly IMongoService mongo;
        private readonly IDslService service;
        private readonly ILogger logger;

        public AvailabilityRequestConsumer(
            ILogger<AvailabilityRequestConsumer> logger,
            IBus bus,
            ICache cache,
            IMongoService mongoService,
            IDslService dslService)
            : base(logger)
        {
            this.bus = bus;
            this.cache = cache;
            this.mongo = mongoService;
            this.service = dslService;
            this.logger = logger;
        }

        public override async Task Consume(ConsumeContext<AvailabilityRequestHook> context)
        {
            this.Log(context);

            // load operation by id. We nned this to get the initial OC so the EposResponseConsumer will know where to route the response in the bus.
            var parent = EasyOperationService.FromDatabase(this.mongo, context.Message.OperationId);

            // new operation with reaction -> EposResponseConsumer.
            using (var ctx = new EasyOperationService(
                this.mongo,
                context.PrepareOperation(parent.Current, this.CreateReaction<EposDslCacheItem, EposResponseConsumer>())))
            {
                ctx.Current.Model = EasyProcessService.CreateAvailability(ctx.Current);

                await this.bus.Publish<EposRequestItem>(await this.service.GetModelAsync(EEposRequestType.DslAvailability, ctx));
            }
        }
    }
}
