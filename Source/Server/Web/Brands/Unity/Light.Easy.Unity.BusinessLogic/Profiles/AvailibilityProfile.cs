namespace Light.Easy.Unity.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Domain.Messaging.Responses;

    public class AvailabilityProfile : Profile
    {
        public AvailabilityProfile()
        {
            this.CreateMap<SelfCareWebServiceReference.pscBuilding, AvailabilityProduct>()
                .ForMember(src => src.Id, dest => dest.MapFrom(d => d.region))
                .ForMember(src => src.Name, dest => dest.MapFrom(d => d.region)); // TODO MAP IS CORRECT?

            this.CreateMap<SelfCareWebServiceReference.pscGetBuildingsResult, AvailabilityBrand>().ForMember(src => src.Products, dest => dest.MapFrom(d => d.@return));
        }
    }
}
