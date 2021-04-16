namespace Light.Easy.Dsl.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Domain.Messaging.Responses;
    using System.Xml.Linq;

    public class AvailabilityProfile : Profile
    {
        public AvailabilityProfile()
        {
            this.CreateMap<XDocument, AvailabilityBrand>().ForMember(dest => dest.Products, opt => opt.MapFrom<AvailibilityResolver>());
        }
    }
}
