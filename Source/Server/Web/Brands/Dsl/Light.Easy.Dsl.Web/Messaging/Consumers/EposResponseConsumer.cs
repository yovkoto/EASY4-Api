namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using System.Threading.Tasks;

    public class EposResponseConsumer : EposConsumerBase, IConsumer<EposDslCacheItem>
    {
        public EposResponseConsumer(
            IBus bus,
            ICache cache,
            IMongoService mongo)
            : base(bus, cache, mongo)
        {
        }

        public async Task Consume(ConsumeContext<EposDslCacheItem> context)
        {
            System.Diagnostics.Trace.WriteLine("Consume dsl epos callback: " + context.Message.TaskId);

            try
            {
                using (var svc = EasyOperationService.FromDatabase(this.mongo, context.Message.OperationId))
                {
                    var data = await Parser.Process(context.Message);

                    // todo: (2024-01-14) sm: stupid as fuck link int better
                    (data.Result as IBusCorrelation).CorrelationId = (svc.Current.Child.Child.Model as IBusCorrelation).CorrelationId;

                    await this.bus.Publish(data.Result);
                    //await svc.Current.Child.ReactAsync(this.bus, data.Result);
                }
            }
            catch (System.Exception)
            {

                throw;
            }
        }
    }
}
