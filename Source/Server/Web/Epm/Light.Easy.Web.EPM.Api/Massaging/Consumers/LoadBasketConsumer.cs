namespace Light.Easy.Web.EPM.Api.Massaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.ContractSummary.Domain;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class LoadBasketConsumer : IConsumer<ILoadBasketRequest>
    {
        private readonly ILogger logger;
        private readonly IProductService productService;
        private readonly IHardwareService hardwareService;
        private readonly IOptionService optionService;

        public LoadBasketConsumer(
            IProductService productService,
            IHardwareService hardwareService,
            IOptionService optionService,
            ILogger<LoadBasketConsumer> logger)
        {
            this.logger = logger;
            this.productService = productService;
            this.hardwareService = hardwareService;
            this.optionService = optionService;
        }

        public async Task Consume(ConsumeContext<ILoadBasketRequest> context)
        {
            var selection = context.Message.Context.Selection;
            this.logger.LogInformation($"LoadBasket MessageId: {context.MessageId}");
            List<ProductDTO> products = new List<ProductDTO>();
            var keyNotFound = string.Empty;
            try
            {
                foreach (var c in selection.Children)
                {
                    var p = new ProductDTO()
                    {
                        Hardware = new List<HardwareDTO>(),
                        Options = new List<OptionDTO>()
                    };

                    var epm = await this.productService.GetByKey(c.Id);

                    // product not in epm, so old tarif no further mapping
                    if (epm == null)
                    {
                        await context.RespondAsync<ILoadBasketResponse>(new
                        {
                            CorrelationId = context.Message.CorrelationId
                        });

                        return;
                    }

                    p.Id = c.Id;

                    // preserve for cable
                    p.OsfKey = c.OsfKey == null ? epm.OsfKey : c.OsfKey;
                    p.BusinessUnitId = c.BusinessUnitId;

                    if (c.Children != null)
                    {
                        foreach (var cc in c.Children)
                        {
                            await this.MapChild(p, cc, true, false);
                        }
                    }

                    products.Add(p);
                }

                // some options are delivered more than once (mandatory, inclusve, optional) so filter them
                foreach (var p in products)
                {
                    if (p.Options == null)
                    {
                        continue;
                    }

                    List<OptionDTO> options = new List<OptionDTO>();

                    foreach (var o in p.Options)
                    {
                        if (!options.Select(x => x.Id).Contains(o.Id))
                        {
                            options.Add(o);
                        }
                    }

                    p.Options = options;
                }

                await context.RespondAsync<ILoadBasketResponse>(new
                {
                    CorrelationId = context.Message.CorrelationId,
                    Products = products
                });
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Cannot load Basket with parentid:{context.Message.CorrelationId}{ex.Message}/{ex}");
                throw;
            }
        }

        private async Task MapChild(
            ProductDTO target,
            CsTree current,
            bool isHardware,
            bool skipHardware)
        {
            var hardware = skipHardware ? null : await this.hardwareService.GetByKey(current.Id);

            if (hardware != null)
            {
                target.Hardware.Add(new HardwareDTO()
                {
                    Id = current.Id,
                    OsfKey = current != null && current.OsfKey != null ? current.OsfKey : hardware.OsfKey
                });
            }
            else
            {
                var option = await this.optionService.GetByKey(current.Id);

                if (!isHardware || (isHardware && option != null))
                {
                    target.Options.Add(new OptionDTO()
                    {
                        Id = current.Id,
                        OsfKey = current.OsfKey != null ? current.OsfKey : option == null ? null : option.OsfKey,
                        BrandKey = option == null ? string.Empty : option.Brand.Key
                    });
                }
            }

            if (current.Children != null)
            {
                foreach (var c in current.Children)
                {
                    await this.MapChild(target, c, false, hardware != null);
                }
            }
        }
    }
}
