namespace Light.Easy.Osf.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Osf.Domain.DocumentModels;
    using Light.Easy.Models.DTO.Booking;

    public class OrderDtoProfile : Profile
    {
        public OrderDtoProfile()
        {
            _ = this.CreateMap<OrderDTO, cs>()
                .ForMember(dest => dest.Cable, src => src.MapFrom<CableResolver>())
                .ReverseMap();
        }
    }
}
