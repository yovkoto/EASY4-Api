namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic;
    using MassTransit;
    using System.Threading.Tasks;

    public class EposResponseConsumer : EposConsumerBase, IConsumer<EposDslCacheItem>
    {
        public EposResponseConsumer(ICache cache)
            : base(cache)
        {
        }

        public async Task Consume(ConsumeContext<EposDslCacheItem> context)
        {
            System.Diagnostics.Trace.WriteLine("Consume callback: " + context.Message.TaskId);
        }
    }

    public class EposDslCacheItem : EposCacheItem { }
}
