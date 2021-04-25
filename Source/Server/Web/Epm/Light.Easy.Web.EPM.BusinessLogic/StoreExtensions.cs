namespace Light.Easy.Web.EPM.BusinessLogic
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Services.Mapping;

    public static class StoreExtensions
    {
        /// <summary>
        /// will return the brand with its products, hw and options. but no mappings
        /// </summary>
        /// <param name="brand"></param>
        /// <returns></returns>
        public static BrandDTO ToDTO(this Brand brand)
        {
            var res = new BrandDTO
            {
                Id = brand.Key,
                Name = brand.Name,
                Maps = new List<OptionMapDTO>(),
                Products = brand.Products == null ? new List<ProductDTO>() : brand.Products.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList(),
                Options = brand.Options == null ? new List<OptionDTO>() : brand.Options.Select(x=>MappingProfile.MapperInstance.Map<OptionDTO>(x)).ToList(),
                Hardware = brand.Hardware == null ? new List<HardwareDTO>() : brand.Hardware.Select(x => MappingProfile.MapperInstance.Map<HardwareDTO>(x)).ToList(),
            };

            res.Maps = brand.Maps
                .Join(brand.ProductHardware, m => m.ProductHardwareId, ph => ph.Id, (m, ph) => new { M = m, PH = ph })
                .Join(brand.Products, x => x.PH.ProductId, p => p.Id, (x, p) => new { PH = x.PH, M = x.M, P = p })
                .Join(brand.Hardware, x => x.PH.HardwareId, h => h.Id, (x, h) => new { PH = x.PH, M = x.M, P = x.P, H = h })
                .Join(brand.Options, x => x.M.OptionId, o => o.Id, (x, o) => new { PH = x.PH, M = x.M, P = x.P, H = x.H, O = o })
                .Select(x => new OptionMapDTO()
                {
                    productId = x.P.Key,
                    optionId = x.O.Key,
                    hardwareId = x.H.Key,
                    businessCase = x.PH.BusinessCase,
                    activationType = x.PH.ActivationType,
                    mandatory = x.M.Mandatory ?? false
                })
                .ToList();

            /*
            foreach (var product in brand.products)
            {
                try
                {
                    var prod = new ProductDTO
                    {
                        id = product.key,
                        name = product.name,
                        osfKey = product.osfKey,
                        creditDebitType = product.CreditDebit,
                        businessCases = (EBusinessCase) product.businessCases,
                        hardware = new List<HardwareDTO>()
                    };

                    
                    foreach (var ph in product.productHardware)
                    {
                        var businessCases = ph
                            .optionMaps
                            .Select(x => new { x.BusinessCase, x.ActivationType })
                            .Distinct()
                            .ToList();

                        foreach (var bc in businessCases)
                        {
                            var maps = ph.optionMaps.Where(x => x.BusinessCase == bc.BusinessCase
                                && x.ActivationType == bc.ActivationType
                                && x.productHardwareId == ph.id)
                                .ToList();

                            var hardware = new HardwareDTO
                            {
                                id = ph.hardware.key,
                                name = ph.hardware.name,
                                businessCase = bc.BusinessCase,
                                activationType = bc.ActivationType,
                            };

                            foreach (var om in maps)
                            {
                                hardware.options.Add(new OptionDTO
                                {
                                    id = om.option.key,
                                    name = om.option.name,
                                    osfKey = om.option.osfKey
                                });

                            }

                            prod.hardware.Add(hardware);
                        }
                    }

                    res.products.Add(prod);
                }
                catch(System.Exception e) {
                    System.Console.WriteLine(e);
                }
            }
            */

            return res;
        }
    }
}
