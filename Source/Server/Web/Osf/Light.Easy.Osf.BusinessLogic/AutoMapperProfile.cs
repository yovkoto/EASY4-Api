namespace Light.Easy.Osf.BusinessLogic
{
    using System.Linq;
    using AutoMapper;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Osf.Domain.GetNBAModels;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<RankedResult, RankedResultResponse>()
                .ForMember(dest => dest.ContainerName, opt => opt.MapFrom(src => "NBA_OSF"))
                .ForMember(dest => dest.OriginAccount, opt => opt.MapFrom(src => src.Packages.FirstOrDefault() != null ? src.Packages.FirstOrDefault().Account : null));

            this.CreateMap<Account, OriginAccount>().ReverseMap();
        }
    }
}
