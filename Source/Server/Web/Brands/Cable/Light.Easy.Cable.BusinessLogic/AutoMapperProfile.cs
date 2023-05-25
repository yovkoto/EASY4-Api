namespace Light.Easy.Web.Cable.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Address, AddressResponse>();

            this.CreateMap<Easy.Domain.Shared.Models.Address, Light.Easy.Cable.Domain.Model.Address>();
        }
    }
}
