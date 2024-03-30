namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using StackExchange.Redis.Extensions.Core.Abstractions;

    public class EposRequestConsumer : EposRequestConsumerBase, IConsumer<IEposRequestMessage>
    {
        public EposRequestConsumer(
            IEposClientService eposClientService,
            ICache cache,
            IRedisDatabase cacheInternalDb,
            ILogger<EposRequestConsumer> logger,
            IBus bus,
            EposContext context)
            : base(eposClientService, cache, cacheInternalDb, logger, context, bus)
        {
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
            this.Logger.LogInformation("Consumed ");
            await this.Consume(context);
        }
    }
}
