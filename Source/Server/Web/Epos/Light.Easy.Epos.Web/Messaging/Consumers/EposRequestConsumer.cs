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
            IEposService eposService,
            IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, eposService, bus)
        {
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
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
            IEposService eposService,
            IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, eposService, bus)
        {
        }

        public Task Consume(ConsumeContext<IEposOutputMessage> context)
        {
            eposService.Push(new
            {
                context.Message.IsPdf,
                context.Message.Requestor,
                context.Message.HasError,
                context.Message.OrderId,
                context.Message.FileName,
                Xml = context.Message.Xml.Value,
                OutputRecieved = DateTime.Now,
                context.Message.InputCreated,
            });

            return Task.CompletedTask;
        }
    }
}
