namespace Light.Easy.Web.EPM.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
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
                Options = brand.Options == null ? new List<OptionDTO>() : brand.Options.Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x)).ToList(),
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
                    mandatory = x.M.Mandatory ?? false,
                    serviceType = (EServiceType)x.O.Type,
                    configType = (EConfigTypeProductSubService)x.M.ConfigTypeId
                })
                .ToList();

            return res;
        }
    }
}
