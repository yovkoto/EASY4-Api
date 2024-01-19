namespace Light.Easy.Osf.BusinessLogic
{
    using System.Linq;
    using AutoMapper;
    using Light.Easy.Osf.Domain.Entities.Nba;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<NbaAnswer, NbaRankedResult>()
                .ForMember(dest => dest.ContainerName, opt => opt.MapFrom(src => "NBA_OSF"))
                .ForMember(dest => dest.OriginAccount, opt => opt.MapFrom(src => src.Packages.FirstOrDefault() != null ? src.Packages.FirstOrDefault().Account : null));
        }
    }
}
