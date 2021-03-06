namespace Light.Easy.Store.BusinessLogic
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using System.Collections.Generic;
    using System.Linq;

    public static class StoreExtensions
    {
        public static BrandDTO ToDTO(this Brand brand)
        {
            var res = new BrandDTO
            {
                id = brand.key,
                name = brand.name
            };

            foreach (var product in brand.Products)
            {
                var prod = new ProductDTO
                {
                    id = product.key,
                    name = product.name
                };

                foreach (var ph in product.ProductHardware)
                {
                    var businessCases = ph
                        .OptionMaps
                        .Select(x => new { x.BusinessCase, x.ActivationType })
                        .Distinct()
                        .ToList();

                    foreach (var bc in businessCases)
                    {
                        var maps = ph.OptionMaps.Where(x => x.BusinessCase == bc.BusinessCase
                            && x.ActivationType == bc.ActivationType
                            && x.ProductHardwareId == ph.id)
                            .ToList();

                        var hardware = new HardwareDTO
                        {
                            id = ph.Hardware.key,
                            name = ph.Hardware.name,
                            BusinessCase = bc.BusinessCase,
                            ActivationType = bc.ActivationType
                        };

                        foreach (var om in maps)
                        {
                            hardware.Options.Add(new OptionDTO
                            {
                                id = om.Option.key,
                                name = om.Option.name
                            });

                        }

                        prod.Hardware.Add(hardware);
                    }
                }

                res.Products.Add(prod);
            }

            return res;
        }
    }
}
