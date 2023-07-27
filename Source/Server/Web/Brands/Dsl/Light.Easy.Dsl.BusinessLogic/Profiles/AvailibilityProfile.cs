namespace Light.Easy.Dsl.BusinessLogic.Profiles
{
    using System.Xml.Linq;
    using AutoMapper;
    using Light.Easy.Domain.Messaging.Responses;

    public class AvailabilityProfile : Profile
    {
        public AvailabilityProfile()
        {
            this.CreateMap<XDocument, AvailabilityBrand>().ForMember(dest => dest.Products, opt => opt.MapFrom<AvailibilityResolver>());
        }
    }
}
