namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using BusinessLogic.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using StackExchange.Redis.Extensions.Core.Abstractions;

    public class EposRequestConsumer : EposRequestConsumerBase, IConsumer<IEposRequestMessage>
    {
        public EposRequestConsumer(
            IEposClientService eposClientService,
            ICache cache,
            IRedisDatabase cacheInternalDb,
            ILogger<EposRequestConsumer> logger,
            IEposLoadService loadService,
            IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, loadService, bus)
        {
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
            // this logic here is not needed because in the EposController when we find the request message from redis we directly send the message

            /*string orderId = context.Message.FileName.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries)[0]; ;
            string key = $"{Environment.MachineName}:requests:{orderId}";
            string endpointName = await cache.GetObjectAsync<string>(key);*/

            await base.Consume(context, string.Empty);
        }
    }

    public class EposOutputConsumer : EposRequestConsumerBase, IConsumer<IEposOutputMessage>
    {
        public EposOutputConsumer(
            IEposClientService eposClientService,
            ICache cache,
            IRedisDatabase cacheInternalDb,
            ILogger<EposRequestConsumer> logger,
            IEposLoadService loadService,
            IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, loadService, bus)
        {
        }

        public async Task Consume(ConsumeContext<IEposOutputMessage> context)
        {
            _ = await context.Message.Xml.Value;
        }
    }
}
