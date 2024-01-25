namespace Light.Easy.Tivano.Web.Messaging
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    //public class PortfolioRequestConsumerDefinition : BaseConsumerDefinition<PortfolioRequestConsumer>
    //{
    //    public PortfolioRequestConsumerDefinition()
    //        : base("get-brand-cache-tivano")
    //    {
    //    }
    //}

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequestHook>
    {
        public PortfolioRequestConsumer()
        {

        }

        public async Task Consume(ConsumeContext<PortfolioRequestHook> context)
        {
            await context.RespondAsync<PortfolioBrand>(new PortfolioBrand(BrandKeys.Tivano)
            {
                Id = BrandKeys.Tivano,
                CorrelationId = context.CorrelationId.Value,
                Raw = JsonConvert.SerializeObject(context.Message.Epm)
            });
        }
    }
}