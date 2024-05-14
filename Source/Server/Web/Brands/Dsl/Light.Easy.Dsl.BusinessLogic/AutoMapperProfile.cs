namespace Light.Easy.Dsl.BusinessLogic
{
    using AutoMapper;
    using Essentials.Epos.Domain.Dsl;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Light.Easy.Domain.Shared.Models.CustomerLogin, Light.Easy.Dsl.Domain.Xml.CustomerLogin>();

            this.CreateMap<Light.Easy.Domain.Shared.Models.Address, AvailabilityRequest.AvailabilityAddress>();
        }
    }
}
