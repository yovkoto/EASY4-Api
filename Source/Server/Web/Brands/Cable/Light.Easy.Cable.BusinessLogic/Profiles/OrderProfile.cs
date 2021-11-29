namespace Light.Easy.Cable.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Models.DTO.Booking;

    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            //this.CreateMap<OrderDTO, OrderBase>().ConvertUsing<OrderResolver>();
            //.ForMember(dst => dst, src => src.MapFrom<OrderResolver>());
        }
    }
}
