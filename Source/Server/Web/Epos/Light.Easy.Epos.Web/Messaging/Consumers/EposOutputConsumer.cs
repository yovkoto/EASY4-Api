namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using StackExchange.Redis.Extensions.Core.Abstractions;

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
