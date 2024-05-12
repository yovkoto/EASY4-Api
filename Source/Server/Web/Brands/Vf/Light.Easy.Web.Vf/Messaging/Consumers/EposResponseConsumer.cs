namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Amazon.Runtime.Internal.Util;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class EposResponseConsumer : EposConsumerBase, IConsumer<EposVfCacheItem>
    {
        public EposResponseConsumer(
            IBus bus,
            Domain.Abstractions.ICache cache,
            IMongoService mongo,
            ILogger<EposResponseConsumer> logger)
            : base(bus, cache, mongo, logger)
        {
        }

        public async Task Consume(ConsumeContext<EposVfCacheItem> context)
        {
            System.Diagnostics.Trace.WriteLine("Consume callback: " + context.Message.TaskId);
        }
    }
}
