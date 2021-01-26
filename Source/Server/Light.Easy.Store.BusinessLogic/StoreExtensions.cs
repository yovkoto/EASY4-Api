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
<<<<<<< HEAD
            BrandDTO res = new BrandDTO(brand.Key, brand.Name);

            foreach (var product in brand.Products)
            {
                var prod = new ProductDTO(product.Key, product.Name);
=======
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
>>>>>>> sample-saga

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

<<<<<<< HEAD
                        var hardware = new HardwareDTO(ph.Hardware.Key, ph.Hardware.Name)
                        {
=======
                        var hardware = new HardwareDTO
                        {
                            Id = ph.Hardware.Key,
                            Name = ph.Hardware.Name,
>>>>>>> sample-saga
                            BusinessCase = bc.BusinessCase,
                            ActivationType = bc.ActivationType
                        };

                        foreach (var om in maps)
                        {
<<<<<<< HEAD
                            hardware.Options.Add(new OptionDTO(om.Option.Key, om.Option.Name));
=======
                            hardware.Options.Add(new OptionDTO
                            {
                                Id = om.Option.Key,
                                Name = om.Option.Name
                            });

>>>>>>> sample-saga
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
