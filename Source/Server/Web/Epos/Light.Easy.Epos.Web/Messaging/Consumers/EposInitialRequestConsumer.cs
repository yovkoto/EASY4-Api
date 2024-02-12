namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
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
            IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, loadService, bus)
        {
        }

        /// <summary>
        /// Take the initial request from Epos
        /// Find the pod with the least traffic in the bus queue
        /// forward traffic to the queue and save the request to redis
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task Consume(ConsumeContext<IInitialEposRequestMessage> context)
        {
            var eposClient = await this.loadService.GetEposClientWithLeastLoad();
            await this.loadService.IncrementKeyValue(eposClient.Key);

            string orderId = context.Message.FileName.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries)[0]; ;
            string key = $"{eposClient.Key}:requests:{orderId}";
            string endpointName = $"epos-request-{eposClient.Key}";

            await cache.SetObjectAsync(key, endpointName, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
            await base.Consume(context, endpointName);
        }
    }
}
