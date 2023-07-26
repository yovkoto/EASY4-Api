namespace Light.Easy.Web.EPM.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.EPM.Domain.Filter;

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

            this.CreateMap<Hardware, HardwareDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Key));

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

            // .ForMember(t => t.CategoryId, s => s.MapFrom(d => d.CategoryId))
            // .ForPath(t => t.Config.Family, s => s.MapFrom(d => d.Family));
        }
    }
}
