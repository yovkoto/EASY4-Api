namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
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
        public EposInitialRequestConsumer(IEposClientService eposClientService, ICache cache, IRedisDatabase cacheInternalDb, ILogger<EposRequestConsumer> logger, IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, bus)
        {
        }

        public async Task Consume(ConsumeContext<IInitialEposRequestMessage> context)
        {
            //save the machine name 
            //k8s pod on int or prod with Enviroment.MachineName
            string orderId = context.Message.FileName.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries)[0]; ;
            string key = $"{ContainerContext.Current.Configuration.AppKey}:requests:{orderId}";
            await this.cache.SetObjectAsync(key, $"epos-request-{Environment.MachineName}", (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
            await base.Consume(context);
        }
    }
}
