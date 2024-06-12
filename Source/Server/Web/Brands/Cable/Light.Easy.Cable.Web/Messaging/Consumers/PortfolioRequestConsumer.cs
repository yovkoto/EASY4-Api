namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Cable.Domain.Model.OrderBase;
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
        private readonly ICache cache;

        private readonly BrandCache brandCache;

        private readonly IBrandApiService brandApiService;

        private readonly ILogger<PortfolioRequestConsumer> logger;

        public PortfolioRequestConsumer(
            ILogger<PortfolioRequestConsumer> logger,
            IBrandApiService brandApiService,
            ICache cache)
        {
            this.logger = logger;

            this.brandApiService = brandApiService;

            this.brandCache = new BrandCache(this.brandApiService, cache);
        }

        public async Task Consume(ConsumeContext<PortfolioRequestHook> context)
        {
            this.logger.LogInformation($"{typeof(PortfolioRequestConsumer).FullName} {ContainerContext.Current.Configuration.AppKey} {context.Message.CorrelationId}");

            var dataFromExportBrands = context.Message.Epm;

            if (this.brandCache.Data.ApiPortfolio == null)
            {
                // fetch it ?
            }
            else
            {
                foreach (var p in this.brandCache.Data.ApiPortfolio.Portfolio.Cable)
                {
                    var brandProduct = dataFromExportBrands.Products.Where(x => x.Id == p.Id).FirstOrDefault();

                    if (brandProduct == null)
                    {
                        continue;
                    }

                    // parse hardware
                    foreach (var el in p.Elements.Where(x => x.ElementType == EElementType.Devices))
                    {
                        var brandSub = dataFromExportBrands.Hardware.Where(x => x.Id == el.Metaname).ToList();

                        // not available in epm so add it to global subs
                        if (brandSub == null)
                        {
                            var s = new Easy.Web.EPM.Domain.HardwareEPM()
                            {
                                Id = el.Metaname,
                                Name = el.Name,
                                ActivationFee = new FeeDTO(),
                                MonthlyFee = new FeeDTO()
                            };

                            var pr = el.Prices.Count > 0 ? el.Prices.First() : null;

                            if (pr != null && pr.Type != EPriceType.undefined)
                            {
                                if (pr.Type == EPriceType.MONTHLY)
                                {
                                    s.MonthlyFee.Price = (int)pr.Amount * 100; // this is wrong the price is never int
                                }
                                else
                                {
                                    s.ActivationFee.Price = (int)pr.Amount * 100; // this is wrong the price is never int
                                }
                            }

                            dataFromExportBrands.Hardware.Add(s);
                        }

                        if (el.Available || el.Mandatory)
                        {
                            brandProduct.Hardware = new List<ActivationProductSubJson>();

                            // actually in kabel product sub is never configured in EPM
                            brandProduct.Hardware.Add(new ActivationProductSubJson()
                            {
                                BusinessCase = EBusinessCase.bnt,
                                Id = el.Metaname,
                                Services = p.Elements
                                    .Where(x => x.ElementType == EElementType.Optionen && x.Available)
                                    .Select(x => new ActivationProductSubServiceJson()
                                    {
                                        Service_id = x.Metaname,
                                        Mandatory = x.Mandatory ? 1 : 0
                                    })
                                    .ToList()
                            });
                        }
                    }

                    foreach (var el in p.Elements.Where(x => x.ElementType == EElementType.Optionen))
                    {
                        var brandSvc = dataFromExportBrands.Options.Where(x => x.Id == el.Metaname).ToList();

                        if (brandSvc == null)
                        {
                            var s = new OptionEPM()
                            {
                                Id = el.Metaname,
                                Name = el.Name,
                                ActivationFee = new FeeDTO(),
                                MonthlyFee = new FeeDTO()
                            };

                            var pr = el.Prices.Count > 0 ? el.Prices.First() : null;

                            if (pr != null && pr.Type != EPriceType.undefined)
                            {
                                if (pr.Type == EPriceType.MONTHLY)
                                {
                                    s.MonthlyFee.Price = (int)pr.Amount * 100;
                                }
                                else
                                {
                                    s.ActivationFee.Price = (int)pr.Amount * 100;
                                }
                            }

                            dataFromExportBrands.Options.Add(s);
                        }
                    }
                }
            }

            await context.RespondAsync<PortfolioBrand>(new PortfolioBrand(BrandKeys.Cable2)
            {
                Id = ContainerContext.Current.Configuration.AppKey,
                CorrelationId = context.CorrelationId.Value,
                Raw = JsonConvert.SerializeObject(dataFromExportBrands)
            });
        }
    }
}
