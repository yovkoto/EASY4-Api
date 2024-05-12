namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Amazon.Runtime.Internal.Util;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class EposResponseConsumer : EposConsumerBase, IConsumer<EposDslCacheItem>
    {
        public EposResponseConsumer(
            IBus bus,
            Easy.Domain.Abstractions.ICache cache,
            IMongoService mongo,
            ILogger<EposResponseConsumer> logger)
            : base(bus, cache, mongo, logger)
        {
        }

        // callback from epos.ms will be delivered here.
        public async Task Consume(ConsumeContext<EposDslCacheItem> context)
        {
            System.Diagnostics.Trace.WriteLine("Consume dsl epos callback: " + context.Message.TaskId);

            try
            {
                using (var svc = EasyOperationService.FromDatabase(this.mongo, context.Message.OperationId))
                {
                    var data = await Parser.Process(context.Message);

                    // if reaction is HUB - then Child.Child contains the orifginal correlationid, otherwiese the context itself
                    (data.Result as IBusCorrelation).CorrelationId = svc.Current.Child.Child == null ?
                        (svc.Current.Child.Model as IBusCorrelation).CorrelationId : (svc.Current.Child.Child.Model as IBusCorrelation).CorrelationId;

                    await this.bus.Publish(data.Result);
                }
            }
            catch (System.Exception e)
            {
                this.logger.LogError(e.ToString());

                throw e;
            }
        }
    }
}
