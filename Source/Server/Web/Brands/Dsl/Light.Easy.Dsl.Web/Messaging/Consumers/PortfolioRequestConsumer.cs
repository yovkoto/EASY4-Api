namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class PortfolioRequestConsumerDefinition : BaseConsumerDefinition<PortfolioRequestConsumer>
    {
        public PortfolioRequestConsumerDefinition()
            : base()
        {
        }
    }

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequest>
    {
        public PortfolioRequestConsumer()
        {
        }

        public async Task Consume(ConsumeContext<PortfolioRequest> context)
        {
            var dataFromExportBrands = context.Message.Epm;

            await context.RespondAsync<PortfolioResponse>(new
            {
                context.Message.CorrelationId,
                RequestId = context.Message.CorrelationId,
                ResponseBrandsCacheFromService = new PortfolioBrand(BrandKeys.Dsl)
                {
                    Data = dataFromExportBrands
                }
            });
        }
    }
}
