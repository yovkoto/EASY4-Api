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
            if (context.Message.VoId == null || context.Message.Brand == null)
            {
                return;
            }

            var amResult = this.dealerCache.GetDealer(context.Message.VoId);

            // to do what is left here is if we want we also need to filter the services in each combination in product-sub-sl
            // in general it is not obligotory because in the ui we are saying give me the certain service rom sl and search for it by id in brands.Options
            if (amResult != null)
            {
                List<OptionEPM> filteredServices = context.Message.Brand.Options.AsQueryable().ApplyFilter<OptionEPM, EDealerType>(new FilterConfig()
                {
                    DataField = "RetailChannelIdValue",
                    Expression = EFilterExpression.oneof,
                    TargetValue = EnumHelper.GetChecked<EDealerType>((EDealerType)amResult.AccountTypeId).Select(x => x).ToList()
                }).ToList();

                context.Message.Brand.Options = filteredServices;
                context.Message.Brand.Filtered = true;

                await context.RespondAsync<IGetBrandsCacheResponse>(new
                {
                    context.Message.CorrelationId,
                    RequestId = context.Message.CorrelationId,
                    ResponseBrandsCacheFromService = new GetBrandsCacheResponse
                    {
                        Brand = context.Message.Brand,
                        Brands = new List<BrandEPM>()
                    },
                });
            }
        }
    }
}
