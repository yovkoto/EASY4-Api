using AutoMapper;
using Light.Easy.Domain.Data;
using Light.Easy.Domain.Data.DTO;

namespace Light.Easy.Web.EPM.BusinessLogic
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<ProductProperty, PropertyDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.property.name))
                .ForMember(t => t.value, s => s.MapFrom(d => d.value));

            this.CreateMap<int, FeeDTO>()
                .ForMember(t => t.price, s => s.MapFrom(d => d));
        }
    }
}
