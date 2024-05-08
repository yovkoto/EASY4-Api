namespace Light.Easy.Web.Vf.Messaging.Consumers
{
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using System.Linq;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Extensions;
    using Light.Easy.Domain.Messaging.Tools;
    using Light.Easy.Domain.Messaging.Responses;
    using static Light.Easy.Domain.Common.Constants;
    using Newtonsoft.Json;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Common.Context;

    public class PortfolioRequestConsumerDefinition : BaseConsumerDefinition<PortfolioRequestConsumer>
    {
        public PortfolioRequestConsumerDefinition()
            : base()
        {
        }
    }

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequestHook>
    {
        private readonly IStoreWebService storeWebService;

        private readonly IDealerCache dealerCache;

        private readonly ILogger<PortfolioRequestConsumer> logger;

        public PortfolioRequestConsumer(
            ILogger<PortfolioRequestConsumer> logger,
            IStoreWebService storeWebService,
            IDealerCache dealerCache)
        {
            this.storeWebService = storeWebService;

            this.dealerCache = dealerCache;
            
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<PortfolioRequestHook> context)
        {
            this.logger.LogDebug($"{typeof(PortfolioRequestConsumer).FullName} {ContainerContext.Current.Configuration.AppKey} {context.Message.CorrelationId}");

            var user = context.GetPrincipal();

            if (user == null)
            {
                return;
            }

            var amResult = this.dealerCache.GetDealer(user.VoId);

            // to do what is left here is if we want we also need to filter the services in each combination in product-sub-sl
            // in general it is not obligotory because in the ui we are saying give me the certain service rom sl and search for it by id in brands.Options
            if (amResult != null)
            {
                List<OptionEPM> filteredServices = context.Message.Epm.Options.AsQueryable().ApplyFilter<OptionEPM, EDealerType>(new FilterConfig()
                {
                    DataField = "RetailChannelIdValue",
                    Expression = EFilterExpression.oneof,
                    TargetValue = EnumHelper.GetChecked<EDealerType>((EDealerType)amResult.AccountTypeId).Select(x => x).ToList()
                }).ToList();

                context.Message.Epm.Options = filteredServices;
            }

            await context.RespondAsync<PortfolioBrand>(new PortfolioBrand()
            {
                Id = BrandKeys.Vodafone,
                CorrelationId = context.Message.CorrelationId,
                Raw = JsonConvert.SerializeObject(context.Message.Epm)
            });
        }
    }
}
