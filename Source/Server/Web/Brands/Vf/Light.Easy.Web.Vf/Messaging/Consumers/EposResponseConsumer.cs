namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using System.Threading.Tasks;

    public class EposResponseConsumer : EposConsumerBase, IConsumer<EposVfCacheItem>
    {
        public EposResponseConsumer(
            IBus bus,
            ICache cache,
            IMongoService mongo)
            : base(bus, cache, mongo)
        {
        }

        public async Task Consume(ConsumeContext<EposVfCacheItem> context)
        {
            System.Diagnostics.Trace.WriteLine("Consume callback: " + context.Message.TaskId);
        }
    }
}
