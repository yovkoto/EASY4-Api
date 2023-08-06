namespace Light.Easy.Web.Vf.Messaging
{
    using GreenPipes;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;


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

        public GetBrandsCacheConsumerVF(IStoreWebService storeWebService)
        {
            this.storeWebService = storeWebService;
        }

        public async Task Consume(ConsumeContext<GetBrandsCacheRequest> context)
        {
            // this is probably not correct in general most probably
            // the request from MS to saga as a type should not be the same like from saga to the coresponding MS
            if (context.Message.Brand == null)
            {
                return;
            }


            var dataFromExportBrands = context.Message.Brand;
            var amResult = this.storeWebService.GetAccountFullInfo(context.Message.VoId);
            if (amResult != null)
            {
                int shopVoidType = amResult.AccountTypeId;
                var filtered = new List<OptionEPM>();

                dataFromExportBrands.Options.ForEach(x =>
                {
                    if (x.RetailChannelId != (int)EServiceVisibilityByVoid.NoInfo)
                    {
                        if (shopVoidType == (int)EDealerType.Online)
                        {
                            if (x.RetailChannelId == (int)EServiceVisibilityByVoid.Online || x.RetailChannelId == (int)EServiceVisibilityByVoid.Both)
                            {
                                filtered.Add(x);
                            }
                        }
                        else
                        {
                            if (x.RetailChannelId == (int)EServiceVisibilityByVoid.Offline || x.RetailChannelId == (int)EServiceVisibilityByVoid.Both)
                            {
                                filtered.Add(x);
                            }
                        }
                    }
                });

                dataFromExportBrands.Options = filtered;
                dataFromExportBrands.Filtered = true;
                await context.RespondAsync<IGetBrandsCacheResponse>(new
                {
                    context.Message.CorrelationId,
                    RequestId = context.Message.CorrelationId,
                    ResponseBrandsCacheFromService = new GetBrandsCacheResponse
                    {
                        Brand = dataFromExportBrands,
                        Brands = new List<BrandEPM>(),
                    },
                });
            }
        }
    }
}
