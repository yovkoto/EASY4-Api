namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using System.Threading.Tasks;

    public class EposResponseConsumer : EposConsumerBase, IConsumer<EposDslCacheItem>
    {
        public EposResponseConsumer(
            ICache cache,
            IMongoService mongo)
            : base(cache, mongo)
        {
        }

        public async Task Consume(ConsumeContext<EposDslCacheItem> context)
        {
            System.Diagnostics.Trace.WriteLine("Consume dsl epos callback: " + context.Message.TaskId);
        }
    }
}
