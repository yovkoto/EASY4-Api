namespace Light.Easy.Osf.BusinessLogic.Profiles
{
    using AutoMapper;
    using System;

    public class ContractSummaryEntityProfile : Profile
    {
        public ContractSummaryEntityProfile()
        {
            this.CreateMap<ContractSummaryCache, Domain.Entities.ContractSummary>()
                .ForMember(dst => dst.ProcessId, src => src.MapFrom(s => s.ProcessId))
                .ForMember(dst => dst.VoId, src => src.MapFrom(s => s.VoId))
                .ForMember(dst => dst.ContractSummaryId, src => src.MapFrom(s => s.ContractSummaryId))
                .ForMember(dst => dst.ArchivedContractSummaryId, src => src.MapFrom(s => s.ArchivedContractSummaryId))
                .ForMember(dst => dst.FileName, src => src.MapFrom(s => s.FileName))
                .ForMember(dst => dst.Created, src => src.MapFrom(s => DateTime.Now));

        }
    }
}
