namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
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
            IEposLoadService loadService,
            IBus bus, IOptionsMonitor<EposSettings> settings)
            : base(eposClientService, cache, cacheInternalDb, logger, loadService, bus, settings)
        {
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
            // this logic here is not needed because in the EposController when we find the request message from redis we directly send the message
            var eposClient = await this.LoadService.GetEposClientWithLeastLoad();
            await this.LoadService.SetEposLoadData(eposClient.Key, default, default, 1);

            var orderId = context.Message.FileName.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries)[0];
            var key = $"{eposClient.Key}:requests:{orderId}";
            var endpointName = $"epos-request-{eposClient.Key}";

            await this.Cache.SetObjectAsync(key, endpointName, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
            await this.Consume(context, endpointName);
        }
    }
}
