namespace Light.Easy.Cable.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Cable.Domain.Model;

    public class AvailabilityProfile : Profile
    {
        public AvailabilityProfile()
        {
            this.CreateMap<Address, AvailabilityProduct>()
                .ForMember(src => src.Id, dest => dest.MapFrom(d => d.AddressId))
                .ForMember(src => src.Name, dest => dest.MapFrom(d => d.Region));

            this.CreateMap<ServiceAddresses, AvailabilityBrand>().ForMember(src => src.Products, dest => dest.MapFrom(d => d.serviceAddresses));
        }
    }
}
