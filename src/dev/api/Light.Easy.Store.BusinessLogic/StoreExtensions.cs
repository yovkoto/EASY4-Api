using Light.Easy.Models.DTO.Store;
using Light.Easy.Store.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Light.Easy.Store.BusinessLogic
{
    public static class StoreExtensions
    {
        public static BrandDTO ToDTO(this Brand brand) {
            BrandDTO res = new BrandDTO(brand.key, brand.name);

            foreach (var product in brand.products) {
                var prod = new ProductDTO(product.key, product.name);

                foreach (var ph in product.productHardware) {
                    var businessCases = ph.optionMaps.Select(x => new { x.businessCase, x.activationType }).Distinct().ToList();

                    foreach (var bc in businessCases) {
                        var maps = ph.optionMaps.Where(x => x.businessCase == bc.businessCase
                            && x.activationType == bc.activationType
                            && x.productHardwareId == ph.id)
                            .ToList();

                        var hardware = new HardwareDTO(ph.hardware.key, ph.hardware.name)
                        {
                            businessCase = bc.businessCase,
                            activationType = bc.activationType
                        };

                        foreach (var om in maps)
                        {
                            hardware.options.Add(new OptionDTO(om.option.key, om.option.name) { 
                                
                            });
                        }

                        prod.hardware.Add(hardware);
                    }
                }

                res.products.Add(prod);
            }

            return res;
        }
    }
}
