namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using StackExchange.Redis.Extensions.Core.Abstractions;

    public class EposInitialRequestConsumerDefinition : BaseConsumerDefinition<EposInitialRequestConsumer>
    {
        public EposInitialRequestConsumerDefinition()
            : base(null)
        {
        }

        protected override int RetryInterval => 5_000;
    }

    public class EposInitialRequestConsumer : EposRequestConsumerBase, IConsumer<IInitialEposRequestMessage>
    {
        public EposInitialRequestConsumer(
            IEposClientService eposClientService,
            ICache cache,
            IRedisDatabase cacheInternalDb,
            ILogger<EposRequestConsumer> logger,
            IEposLoadService loadService,
            IBus bus, IOptionsMonitor<EposSettings> settings)
            : base(eposClientService, cache, cacheInternalDb, logger, loadService, bus, settings)
        {
        }

        /// <summary>
        /// Take the initial request from Epos
        /// Find the pod with the least traffic in the bus queue
        /// forward traffic to the queue and save the request to redis.
        /// </summary>
        /// <param name="context">Auto-injected by masstransit.</param>
        /// <returns>None just an async Task.</returns>
        public async Task Consume(ConsumeContext<IInitialEposRequestMessage> context)
        {
            if (context != null)
            {
                var eposClient = await this.LoadService.GetEposClientWithLeastLoad();
                await this.LoadService.SetEposLoadData(eposClient.Key, DateTime.Now, default, 1);

                string orderId = context.Message.FileName.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries)[0];
                string key = $"{eposClient.Key}:requests:{orderId}";
                string endpointName = $"epos-request-{eposClient.Key}";

                await this.Cache.SetObjectAsync(key, endpointName, Constants.CacheLifetimes.CacheOneDayMinutes);
                await this.Consume(context, endpointName);
            }
            else
            {
                throw new ArgumentNullException(nameof(context));
            }
        }
    }
}
