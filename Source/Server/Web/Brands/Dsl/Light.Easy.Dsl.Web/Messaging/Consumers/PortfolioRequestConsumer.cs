namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class PortfolioRequestConsumerDefinition : BaseConsumerDefinition<PortfolioRequestConsumer>
    {
        public PortfolioRequestConsumerDefinition()
            : base()
        {
        }
    }

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequestHook>
    {
        private readonly ILogger<PortfolioRequestConsumer> logger;

        public PortfolioRequestConsumer(ILogger<PortfolioRequestConsumer> logger)
        {
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<PortfolioRequestHook> context)
        {
            this.logger.LogInformation($"{typeof(PortfolioRequestConsumer).FullName} {ContainerContext.Current.Configuration.AppKey} {context.Message.CorrelationId}");

            await context.RespondAsync<PortfolioBrand>(new PortfolioBrand(BrandKeys.Dsl)
            {
                Id = ContainerContext.Current.Configuration.AppKey,
                CorrelationId = context.CorrelationId.Value,
                Raw = JsonConvert.SerializeObject(context.Message.Epm)
            });
        }
    }
}
