using AutoMapper;
using Light.Easy.Domain.Data;
using Light.Easy.Domain.Data.DTO;

namespace Light.Easy.Web.EPM.BusinessLogic
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Product, ProductDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.key));

            this.CreateMap<Option, OptionDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.key));

            this.CreateMap<Hardware, HardwareDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.key));

            this.CreateMap<ProductProperty, PropertyDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.property.name))
                .ForMember(t => t.value, s => s.MapFrom(d => d.value));

            this.CreateMap<int, FeeDTO>()
                .ForMember(t => t.price, s => s.MapFrom(d => d));
        }
    }
}
