namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic;
    using MassTransit;
    using System.Threading.Tasks;

    public class EposResponseConsumer : EposConsumerBase, IConsumer<EposCacheItem>
    {
        public EposResponseConsumer(ICache cache)
            : base(cache)
        {
        }

        public async Task Consume(ConsumeContext<EposCacheItem> context)
        {
            System.Diagnostics.Trace.WriteLine("Consume callback: " + context.Message.TaskId);
        }
    }
}
