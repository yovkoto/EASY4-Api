namespace Light.Easy.Web.Vf.Messaging
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using GreenPipes;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;

    public class GetBrandsCacheConsumerVFDefinition : MassTransit.Definition.ConsumerDefinition<GetBrandsCacheConsumerVF>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 3;

        public GetBrandsCacheConsumerVFDefinition()
        {
            this.EndpointName = "get-brand-cache-vf";
            this.ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<GetBrandsCacheConsumerVF> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));
            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class GetBrandsCacheConsumerVF : IConsumer<GetBrandsCacheRequest>
    {
        private readonly IStoreWebService storeWebService;
        private readonly IDealerCache dealerCache;

        public GetBrandsCacheConsumerVF(IStoreWebService storeWebService, IDealerCache dealerCache)
        {
            this.storeWebService = storeWebService;
            this.dealerCache = dealerCache;
        }

        public async Task Consume(ConsumeContext<GetBrandsCacheRequest> context)
        {
            if (context.Message.VoId == null)
            {
                return;
            }

            var brandEPM = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);
            var amResult = this.dealerCache.GetDealer(context.Message.VoId);

            if (amResult != null)
            {
                int shopVoidType = amResult.AccountTypeId;
                var filtered = new List<OptionDTO>();

                List<OptionDTO> filteredServices = brandEPM.Options.AsQueryable().ApplyFilter<OptionDTO, EDealerType>(new FilterConfig()
                {
                    DataField = "RetailChannelId",
                    Expression = EFilterExpression.oneof,
                    TargetValue = EnumHelper.GetChecked<EDealerType>((EDealerType)amResult.AccountTypeId).Select(x => x).ToList()
                }).ToList();

                brandEPM.Options = filtered;
                brandEPM.Filtered = true;

                await context.RespondAsync<IGetBrandsCacheResponse>(new
                {
                    context.Message.CorrelationId,
                    RequestId = context.Message.CorrelationId,
                    ResponseBrandsCacheFromService = new GetBrandsCacheResponse
                    {
                        Brand = brandEPM,
                        Brands = new List<BrandDTO>(),
                    },
                });
            }
        }
    }
}
