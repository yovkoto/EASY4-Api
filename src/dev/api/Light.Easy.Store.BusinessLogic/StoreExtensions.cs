namespace Light.Easy.Store.BusinessLogic
{
    using Light.Easy.Models.DTO.Store;
    using Light.Easy.Store.Domain;
    using System.Collections.Generic;
    using System.Linq;

    public static class StoreExtensions
    {
        public static BrandDTO ToDTO(this Brand brand)
        {
            BrandDTO res = new BrandDTO(brand.Key, brand.Name);

            foreach (var product in brand.Products)
            {
                var prod = new ProductDTO(product.Key, product.Name);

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

                        var hardware = new HardwareDTO(ph.Hardware.Key, ph.Hardware.Name)
                        {
                            BusinessCase = bc.BusinessCase,
                            ActivationType = bc.ActivationType
                        };

                        foreach (var om in maps)
                        {
                            hardware.Options.Add(new OptionDTO(om.Option.Key, om.Option.Name));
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
