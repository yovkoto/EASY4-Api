namespace Light.Easy.Web.EPM.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.EPM.Domain.Filter;
    using System.Collections.Generic;
    using System.Linq;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<ProductFamily, ProductFamilyDTO>();

            this.CreateMap<ProductCategory, ProductCategoryDTO>();

            this.CreateMap<Product, ProductDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Key));

            // .ForMember(t => t.CategoryId, s => s.MapFrom(d => d.CategoryId))
            // .ForPath(t => t.Config.Family, s => s.MapFrom(d => d.Family));
            this.CreateMap<Option, OptionDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Key));

            this.CreateMap<Product, CmSupportEntity>()
                .ForMember(x => x.Brand, s => s.MapFrom(d => d.Brand.Key))
                .ForMember(x => x.Id, s => s.Ignore())
                .ForMember(x => x.Key, s => s.MapFrom(d => d.Key))
                .ForMember(x => x.OsfKey, s => s.MapFrom(d => d.OsfKey));

            this.CreateMap<Hardware, HardwareDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Key));

            this.CreateMap<Hardware, HardwareGroupedByKeyAndBrand>()
                  .ForMember(dest => dest.CombinedKey, opt => opt.MapFrom(src => src.BrandId))
                  .ForMember(dest => dest.Hardware, opt => opt.Ignore());

            this.CreateMap<IEnumerable<Hardware>, IEnumerable<HardwareGroupedByKeyAndBrand>>()
                .ConvertUsing((src, _, context) =>
                {
                    var groupedHardwares = src
                        .GroupBy(option => $"{option.Key}!{option.Brand.Key}")
                        .Select(group => new HardwareGroupedByKeyAndBrand
                        {
                            Hardware = context.Mapper.Map<HardwareDTO>(group)
                        });

                    return groupedHardwares;
                });

            this.CreateMap<KeyValuePair<string, Hardware>, HardwareGroupedByKeyAndBrand>()
            .ForMember(dest => dest.CombinedKey, opt => opt.MapFrom(src => src.Key))
            .ForMember(dest => dest.Hardware, opt => opt.MapFrom(src => src.Value));

            this.CreateMap<CmSupportEntity, CableCmSupport>()
            .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Brand))
            .ForMember(dest => dest.ProductKey, opt => opt.MapFrom(src => src.Key))
            .ForMember(dest => dest.OsfKey, opt => opt.MapFrom(src => src.OsfKey));

            this.CreateMap<Product, OteloCmSupport>()
                .ForMember(x => x.ProductKey, s => s.MapFrom(d => d.Key))
                .ForMember(x => x.HardwareKey, s => s.MapFrom(d => d.ProductHardware.Where(x => x.ProductId == d.Id).FirstOrDefault().Hardware.Key))
                .ForMember(x => x.CmKey, s => s.MapFrom(d => d.ProductHardware.Where(x => x.ProductId == d.Id).FirstOrDefault().CmKey));

            this.CreateMap<ProductProperty, PropertyDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Property.Name))
                .ForMember(t => t.Value, s => s.MapFrom(d => d.Value));

            this.CreateMap<int, FeeDTO>()
                .ForMember(t => t.Price, s => s.MapFrom(d => d));

            this.CreateMap<BrandDTO, Brand>();
            this.CreateMap<PropertyDTO, ProductProperty>()
                .ForMember(t => t.ProductId, x => x.MapFrom(d => d.ProductId))
                .ForMember(t => t.PropertyId, x => x.MapFrom(d => d.PropertyId));

            this.CreateMap<ProductDTO, Product>()
                .ForMember(t => t.ActivationFee, s => s.MapFrom(d => d.ActivationFee.Price))
                .ForMember(x => x.Key, x => x.MapFrom(v => v.Key));

            this.CreateMap<OptionDTO, Option>();
            this.CreateMap<HardwareDTO, Hardware>();

            this.CreateMap<OsfPropertyMapDTO, OsfPropertyMap>();

            this.CreateMap<Product, ProductEPM>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Key));

            this.CreateMap<Product, LinqProductFilterModel>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Key))
                .ForMember(t => t.BrandName, s => s.MapFrom(d => d.Brand.Name));

            this.CreateMap<Blacklist, LinqBlacklistFilterModel>()
                .ForMember(t => t.Key, s => s.MapFrom(d => d.Key));

            this.CreateMap<Blacklist, BlacklistDTO>();
            this.CreateMap<BlacklistDTO, Blacklist>()
                .ForMember(t => t.Key, s => s.MapFrom(d => d.Key));

            this.CreateMap<Brand, BrandDTO>()
                .ForMember(t => t.KeyBrand, s => s.MapFrom(d => d.Key));

            // .ForMember(t => t.CategoryId, s => s.MapFrom(d => d.CategoryId))
            // .ForPath(t => t.Config.Family, s => s.MapFrom(d => d.Family));
        }
    }
}
