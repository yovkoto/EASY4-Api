namespace Light.Easy.Web.Otelo.Messaging.Consumers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Messaging.Tools;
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
        private readonly BrandCache brandCache;

        private DealerCache dealerCache;

        private readonly ILogger<PortfolioRequestConsumer> logger;

        public PortfolioRequestConsumer(
            ILogger<PortfolioRequestConsumer> logger,
            BrandCache brandCache, 
            IBrandApiService brandApiService, 
            ICache cache, 
            IStoreWebService storeWebService)
        {
            this.brandCache = brandCache;

            this.logger = logger;

            this.dealerCache = new DealerCache(brandApiService, storeWebService, cache);
        }

        public async Task Consume(ConsumeContext<PortfolioRequestHook> context)
        {
            this.logger.LogDebug($"{typeof(PortfolioRequestConsumer).FullName} {ContainerContext.Current.Configuration.AppKey} {context.Message.CorrelationId}");

            var principal = context.GetPrincipal();

            await this.dealerCache.Init(principal);

            var dataFromExportBrands = context.Message.Epm;

            foreach (var p in context.Message.Epm.Products)
            {
                p.Hardware = new List<ActivationProductSubJson>();
                p.CatKey = "otelo";

                // product business cases and activationtypes needs to be polished
                var prod = this.dealerCache.tariffs.Where(x => x.Id == p.Id).FirstOrDefault();
                ActivationProductSubJson hw = new ActivationProductSubJson();
                if (prod == null)
                {
                    continue;
                }

                if (prod.Hardware == null)
                {
                    continue;
                }

                prod.Hardware.ForEach(x =>
                {
                    hw.Id = x.Id;
                    hw.Services = new List<ActivationProductSubServiceJson>();

                    x.Options.ForEach(s =>
                    {
                        hw.Services.Add(new ActivationProductSubServiceJson() { Service_id = s.Id, Mandatory = s.Mandatory ? 1 : 0 });
                    });

                    p.Hardware.Add(hw);
                });
            }

            await context.RespondAsync<PortfolioBrand>(new PortfolioBrand()
            {
                Id = BrandKeys.Otelo,
                CorrelationId = context.Message.CorrelationId,
                Raw = JsonConvert.SerializeObject(dataFromExportBrands)
            });
        }
    }
}
