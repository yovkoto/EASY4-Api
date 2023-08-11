namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using StackExchange.Redis.Extensions.Core.Abstractions;

    public class EposInitialRequestConsumer : EposRequestConsumerBase, IConsumer<IInitialEposRequestMessage>
    {
        public EposInitialRequestConsumer(IEposClientService eposClientService, ICache cache, IRedisDatabase cacheInternalDb, ILogger<EposRequestConsumer> logger, IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, bus)
        {
        }

        public async Task Consume(ConsumeContext<IInitialEposRequestMessage> context)
        {
            string orderId = context.Message.FileName.Split(new char[] { '-' }, StringSplitOptions.RemoveEmptyEntries)[0];
            string key = $"{ContainerContext.Current.Configuration.AppKey}:requests:{orderId}";
            await this.cache.SetObjectAsync(key, $"epos-request-{Environment.MachineName}", (int)(DateTime.Today.AddHours(24) - System.DateTime.Now).TotalMinutes);
            await base.Consume(context);
        }
    }
}
