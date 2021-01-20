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
                Id = brand.Key,
                Name = brand.Name
            };

            foreach (var product in brand.Products)
            {
                var prod = new ProductDTO
                {
                    Id = product.Key,
                    Name = product.Name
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
                            && x.ProductHardwareId == ph.Id)
                            .ToList();

                        var hardware = new HardwareDTO
                        {
                            Id = ph.Hardware.Key,
                            Name = ph.Hardware.Name,
                            BusinessCase = bc.BusinessCase,
                            ActivationType = bc.ActivationType
                        };

                        foreach (var om in maps)
                        {
                            hardware.Options.Add(new OptionDTO
                            {
                                Id = om.Option.Key,
                                Name = om.Option.Name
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
