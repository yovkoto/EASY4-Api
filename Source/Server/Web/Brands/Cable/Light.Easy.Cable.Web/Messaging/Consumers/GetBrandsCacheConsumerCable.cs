namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Cable.Domain.Model.OrderBase;

    public class GetBrandsCacheConsumerCableDefinition : MassTransit.Definition.ConsumerDefinition<GetBrandsCacheConsumerCable>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 3;

        public GetBrandsCacheConsumerCableDefinition()
        {
            this.EndpointName = "get-brand-cache-cable";
            this.ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<GetBrandsCacheConsumerCable> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));
            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class GetBrandsCacheConsumerCable : IConsumer<GetBrandsCacheRequest>
    {
        readonly ICache cache;
        private readonly CableCache brandCache;
        readonly IBrandApiService brandApiService;

        public GetBrandsCacheConsumerCable(IBrandApiService brandApiService,
            ICache cache)
        {
            this.brandApiService = brandApiService;
            this.brandCache = new CableCache(this.brandApiService, cache);
        }

        public async Task Consume(ConsumeContext<GetBrandsCacheRequest> context)
        {
            if (context.Message.Brand == null)
            {
                return;
            }

            var dataFromExportBrands = context.Message.Brand;

            // v.g. do not uncomment needs polishing
            //if (this.brandCache.Data.ApiPortfolio == null)
            //{
            //    // fetch it ?
            //}
            //else
            //{
            //    foreach (var p in this.brandCache.Data.ApiPortfolio.Portfolio.Cable)
            //    {
            //        var brandProduct = dataFromExportBrands.Products.Where(x => x.Id == p.id).FirstOrDefault();

            //        if (brandProduct == null)
            //        {
            //            continue;
            //        }

            //        // parse hardware
            //        foreach (var el in p.elements.Where(x => x.ElementType == EElementType.Devices))
            //        {
            //            var brandSub = dataFromExportBrands.Hardware.Where(x => x.Id == el.Metaname).ToList();

            //            // not available in epm so add it to global subs
            //            if (brandSub == null)
            //            {
            //                var s = new Easy.Web.EPM.Domain.HardwareEPM()
            //                {
            //                    Id = el.Metaname,
            //                    Name = el.Name,
            //                    ActivationFee = new FeeDTO(),
            //                    MonthlyFee = new FeeDTO()
            //                };

            //                var pr = el.Prices.Count > 0 ? el.Prices.First() : null;

            //                if (pr != null && pr.Type != EPriceType.undefined)
            //                {
            //                    if (pr.Type == EPriceType.MONTHLY)
            //                    {
            //                        s.MonthlyFee.Price = (int)pr.Amount * 100; // this is wrong the price is never int
            //                    }
            //                    else
            //                    {
            //                        s.ActivationFee.Price = (int)pr.Amount * 100; // this is wrong the price is never int
            //                    }
            //                }

            //                dataFromExportBrands.Hardware.Add(s);
            //            }

                        
            //            if (el.Available || el.Mandatory)
            //            {
            //                var hardwareList = (List<ActivationProductSubJson>)brandProduct.Hardware;

            //                var prodSub = hardwareList.Where(x => x.Id == p.id).FirstOrDefault();
            //                if (prodSub == null)
            //                {
            //                    brandProduct.Hardware.Add(new ActivationProductSubJson()
            //                    {
            //                        BusinessCase = EBusinessCase.bnt,
            //                        Id = el.Metaname,
            //                        Services = p.elements
            //                            .Where(x => x.ElementType == EElementType.Optionen && x.Available)
            //                            .Select(x => new ActivationProductSubServiceJson()
            //                            {
            //                                Service_id = x.Metaname,
            //                                Mandatory = x.Mandatory ? 1 : 0
            //                            })
            //                            .ToList()
            //                    });
            //                }
            //            }
            //        }


            //        foreach (var el in p.elements.Where(x => x.ElementType == EElementType.Optionen))
            //        {
            //            var brandSvc = dataFromExportBrands.Options.Where(x => x.Id == el.Metaname).ToList();

            //            if (brandSvc == null)
            //            {
            //                var s = new OptionEPM()
            //                {
            //                    Id = el.Metaname,
            //                    Name = el.Name,
            //                    ActivationFee = new FeeDTO(),
            //                    MonthlyFee = new FeeDTO()
            //                };

            //                var pr = el.Prices.Count > 0 ? el.Prices.First() : null;

            //                if (pr != null && pr.Type != EPriceType.undefined)
            //                {
            //                    if (pr.Type == EPriceType.MONTHLY)
            //                    {
            //                        s.MonthlyFee.Price = (int)pr.Amount * 100;
            //                    }
            //                    else
            //                    {
            //                        s.ActivationFee.Price = (int)pr.Amount * 100;
            //                    }
            //                }

            //                dataFromExportBrands.Options.Add(s);
            //            }
            //        }
            //    }
            //}

            dataFromExportBrands.Filtered = true;

            await context.RespondAsync<IGetBrandsCacheResponse>(new
            {
                context.Message.CorrelationId,
                RequestId = context.Message.CorrelationId,
                ResponseBrandsCacheFromService = new GetBrandsCacheResponse
                {
                    Brand = dataFromExportBrands,
                    Brands = new List<BrandDTO>(),
                },
            });
        }
    }
}
