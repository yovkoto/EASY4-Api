namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using StackExchange.Redis.Extensions.Core.Abstractions;
    using Microsoft.Extensions.DependencyInjection;
    using Light.Easy.Essentials.Epos.Domain.Web;

    public class EposRequestConsumerDefinition : BaseConsumerDefinition<EposRequestConsumer>
    {
        public EposRequestConsumerDefinition(EposContextConfig context)
            : base(context.GetEndpoint())
        {
        }
    }

    public class EposRequestConsumer : IConsumer<IEposRequestMessage>
    {
        private readonly ILogger<EposRequestConsumer> logger;
        private readonly IEposClientService eposClientService;
        private readonly EposContext eposContext;

        public EposRequestConsumer(
            IEposClientService eposClientService,
            ILogger<EposRequestConsumer> logger,
            EposContext eposContext)
        {
            this.logger = logger;

            this.eposClientService = eposClientService;

            this.eposContext = eposContext;
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
            try
            {
                this.logger.LogInformation($"Epos [{this.eposContext.UniqeClientId}] consumed id: {context.Message.Id} name: {context.Message.Filename}");

                var f = new EposFile()
                {
                    Content = await context.Message.Xml.Value,
                    IsLegacy = context.Message.IsLegacy,
                    Id = context.Message.Id
                };

                var res = await this.eposClientService.SendAsync(f);

                if (res != null)
                {
                    await this.eposContext.ModifyFileAsync(context.Message.Id, (f) =>
                    {
                        f.Status = (int)EEposFileStatus.Done;
                    });
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());
            }
        }
    }
}
