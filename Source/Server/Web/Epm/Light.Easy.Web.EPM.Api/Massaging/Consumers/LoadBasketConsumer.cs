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
            var keyNotFound = String.Empty;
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

                // Todo: 2021-12-05 sm easy3 bugs -> some options are delivered more than once (mandatory, inclusve, optional) so filter them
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

        async Task MapChild(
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
                    OsfKey = current.OsfKey != null ? current.OsfKey : hardware == null ? null : hardware.OsfKey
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
                        OsfKey = current.OsfKey != null ? current.OsfKey : option == null ? null : option.OsfKey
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

        /*
        public async Task Consume(ConsumeContext<ILoadBasketRequest> context)
        {
            var selection = context.Message.Context.Selection;
            this.logger.LogInformation($"LoadBasket MessageId: {context.MessageId}");
            List<ProductDTO> products = new List<ProductDTO>();
            var keyNotFound = String.Empty;
            try
            {
                if (selection.BrandKey == BrandKeys.Cable)
                {
                    foreach (var c in selection.Children)
                    {
                        var p = new ProductDTO();
                        p.Id = c.Id;
                        p.OsfKey = c.OsfKey;
                        p.BusinessUnitId = c.BusinessUnitId;
                        var h = new HardwareDTO();
                        p.Hardware = new List<HardwareDTO>();
                        p.Options = new List<OptionDTO>();

                        foreach (var serv in c.Children)
                        {
                            var isHardware = await this.hardwareService.GetByKey(serv.Id);
                            if (isHardware != null)
                            {
                                h.OsfKey = serv.OsfKey;
                                h.Id = serv.Id;
                                p.Hardware.Add(h);

                                if (serv.Children != null)
                                {
                                    var children = new List<OptionDTO>();

                                    foreach (var cc in serv.Children)
                                    {
                                        var option = new OptionDTO()
                                        {
                                            OsfKey = cc.OsfKey,
                                            Id = cc.Id
                                        };

                                        p.Options.Add(option);
                                    }
                                }
                            }
                            else
                            {
                                var option = new OptionDTO();
                                option.OsfKey = serv.OsfKey;
                                option.Id = serv.Id;

                                if (serv.OsfKey != null)
                                {
                                    if (c.Children != null)
                                    {
                                        var children = new List<OptionDTO>();

                                        foreach (var cc in serv.Children)
                                        {
                                            children.Add(new OptionDTO()
                                            {
                                                OsfKey = cc.OsfKey,
                                                Id = cc.Id
                                            });
                                        }

                                        option.children = children;
                                    }

                                    p.Options.Add(option);
                                }
                            }
                        }

                        products.Add(p);
                    }
                }
                // 2021-12-29 sm disabled => with root
                else if (false && selection.ActivationType == Light.Easy.Domain.Common.Enums.EActivationType.updateContract && selection.BrandKey == BrandKeys.Vodafone)
                {
                    // only in this case booked contract all the info comes from isntallbase BESIDES the hardware
                    // probably in dsl or kabel booked contracts from isntallbase the hardware is a separated element
                    var p = new ProductDTO();
                    if (selection.OsfKey == null) // VVLTW this info does not come from installbase fetch it from epm
                    {
                        var pObj = await this.productService.GetByKey(selection.Id);
                        if (pObj == null)
                        {
                            keyNotFound += $"Product {selection.Id},";
                        }
                        else
                        {
                            p = MappingProfile.MapperInstance.Map<ProductDTO>(pObj);
                        }
                    }
                    else
                    {
                        p.OsfKey = selection.OsfKey;
                    }

                    var h = new HardwareDTO();
                    var hObj = await this.hardwareService.GetByKey(selection.Children[0].Id);
                    if (hObj == null)
                    {
                        keyNotFound += $"Hardware {selection.Children[0].Id},";
                    }
                    else
                    {
                        h = MappingProfile.MapperInstance.Map<HardwareDTO>(hObj);
                        p.Hardware = new List<HardwareDTO>();
                        p.Hardware.Add(h);
                    }

                    p.Options = new List<OptionDTO>();
                    foreach (var c in selection.Children[0].Children)
                    {
                        var option = new OptionDTO();
                        if (!string.IsNullOrEmpty(c.Id))
                        {
                            if (c.OsfKey == null) //vvltw additional service selected by the user
                            {
                                var oObj = await this.optionService.GetByKey(c.Id);
                                if (oObj == null)
                                {
                                    keyNotFound += $"Option {c.Id},";
                                }
                                else
                                {
                                    option = MappingProfile.MapperInstance.Map<OptionDTO>(oObj);
                                }
                            }
                            else
                            {
                                option.OsfKey = c.OsfKey;
                            }

                            if (option?.OsfKey != null) // not present both in isntallbase or EPM
                            {
                                p.Options.Add(option);
                            }
                        }
                    }
                    products.Add(p);
                }
                else if (selection.ActivationType == Light.Easy.Domain.Common.Enums.EActivationType.bookService && (selection.BrandKey == BrandKeys.Vodafone || selection.BrandKey == BrandKeys.Dsl))
                {
                    var p = new ProductDTO();
                    p.OsfKey = selection.OsfKey;

                    var h = new HardwareDTO();
                    var hObj = await this.hardwareService.GetByKey(selection.Children[0].Id);
                    if (hObj == null)
                    {
                        keyNotFound += $"Hardware {selection.Children[0].Id},";
                    }
                    else
                    {
                        h = MappingProfile.MapperInstance.Map<HardwareDTO>(hObj);
                        //h = MappingProfile.MapperInstance.Map<HardwareDTO>(await this.hardwareService.GetByKey(selection.Children[0].Id));
                        p.Hardware = new List<HardwareDTO>();
                        p.Hardware.Add(h);
                    }

                    p.Options = new List<OptionDTO>();
                    foreach (var c in selection.Children[0].Children)
                    {
                        var option = new OptionDTO();
                        if (c.OsfKey == null) //vvltw additional service selected by the user
                        {
                            var oObj = await this.optionService.GetByKey(c.Id);
                            if (oObj == null)
                            {
                                keyNotFound += $"Option {c.Id},";
                            }
                            else
                            {
                                option = MappingProfile.MapperInstance.Map<OptionDTO>(oObj);
                            }
                        }
                        else
                        {
                            option.OsfKey = c.OsfKey;
                        }

                        if (option?.OsfKey != null) // not present both in isntallbase or EPM
                        {
                            p.Options.Add(option);
                        }
                    }
                    products.Add(p);
                }
                else
                {
                    foreach (var c in selection.Children)
                    {
                        //TODO must be selection.id?? in normal resqust it is place for hardware
                        var pObj = await this.productService.GetByKey(c.Id);
                        if (pObj == null)
                        {
                            keyNotFound += $"Product {c.Id},";
                        }
                        else
                        {
                            var p = MappingProfile.MapperInstance.Map<ProductDTO>(pObj);
                            var hObj = await this.hardwareService.GetByKey(c.Children[0].Id);
                            if (hObj == null)
                            {
                                keyNotFound += $"Hardware {c.Children[0].Id},";
                            }
                            else
                            {
                                var h = MappingProfile.MapperInstance.Map<HardwareDTO>(hObj);
                                p.Hardware = new List<HardwareDTO>() { h };
                            }

                            if (c.Children[0].Children.Count > 0)
                            {
                                p.Options = new List<OptionDTO>();

                                foreach (var cc in c.Children[0].Children)
                                {
                                    if (!string.IsNullOrEmpty(cc.Id))
                                    {
                                        var oObj = await this.optionService.GetByKey(cc.Id);
                                        if (oObj == null)
                                        {
                                            keyNotFound += $"Option {cc.Id},";
                                        }
                                        else
                                        {
                                            var o = MappingProfile.MapperInstance.Map<OptionDTO>(oObj);
                                            if (o != null)
                                            {
                                                if (o.OsfKey != null)
                                                {
                                                    p.Options.Add(o);
                                                }
                                            }

                                        }
                                    }
                                }
                            }

                            products.Add(p);
                        }
                    }
                }

                //if hardware or option key in not found in the databae or cash throw ex
                if (!string.IsNullOrEmpty(keyNotFound))
                {
                    throw new EasyException(ErrorCodes.Container.Epm.EpmKeyMissing, $"Missing { keyNotFound }");
                }

                // Todo: 2021-12-05 sm easy3 bugs -> some options are delivered more than once (mandatory, inclusve, optional) so filter them
                foreach (var p in products)
                {
                    if (p.Options == null)
                        continue;

                    List<OptionDTO> options = new List<OptionDTO>();

                    foreach (var o in p.Options)
                    {
                        if (!options.Select(x => x.Id).Contains(o.Id))
                            options.Add(o);
                    }

                    p.Options = options;
                }


                await context.RespondAsync<ILoadBasketResponse>(new
                {
                    CorrelationId = context.Message.CorrelationId,
                    products = products
                });
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Cannot load Basket with parentid:{context.Message.CorrelationId}{ex.Message}/{ex}");
                throw;
            }
        }
        */
    }
}
