namespace Light.Easy.Osf.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Osf.Domain.GetNBAModels;
    using Light.Easy.Osf.Domain.Lead;
    using Light.Easy.Osf.Domain.Lead.Request.App;
    using Light.Easy.Osf.Domain.Lead.Request.External;
    using Light.Easy.Osf.Domain.Lead.Response;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<RankedResult, RankedResultResponse>()
                .ForMember(dest => dest.ContainerName, opt => opt.MapFrom(src => "NBA_OSF"))
                .ForMember(dest => dest.OriginAccount, opt => opt.MapFrom(src => src.Packages.FirstOrDefault() != null ? src.Packages.FirstOrDefault().Account : null));

            this.CreateMap<Account, OriginAccount>().ReverseMap();

            this.CreateMap<SearchLeadAppRequest, SearchLeadExternalRequest>()
                .ForMember(
                    dest => dest.SObjects,
                    opt => opt.MapFrom(src =>
                        new List<SObject>
                        {
                            new SObject
                            {
                                Limit = src.Limit,
                                Where = $"Status IN ({string.Join(", ", src.Statuses.Select(x => $"'{x}'"))}) {string.Format(src.PostalCode != null ? $"AND PostalCode='{src.PostalCode}'" : string.Empty)}"
                            }
                        }))
                .ForMember(dest => dest.In, opt => opt.MapFrom(src => src.LeadSearchFieldType.ToString()));

            this.CreateMap<UpdateLeadAppRequest, UpdateLeadExternalRequest>();
            this.CreateMap<LeadSearchRecord, SearchLeadResponseMsisdn>();
            this.CreateMap<CreateLeadAppRequest, CreateLeadExternalRequest>();
        }
    }
}
