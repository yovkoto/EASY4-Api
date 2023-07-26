// namespace Light.Easy.Osf.BusinessLogic.Profiles
// {
//    using AutoMapper;
//    using Light.Easy.ContractSummary.Domain;
//    using Light.Easy.Domain.Security;
//    using Light.Easy.Models.DTO.Booking;
//    using Newtonsoft.Json;

// public class ContractSummaryEntityProfile : Profile
//    {
//        public ContractSummaryEntityProfile()
//        {
//            this.CreateMap<ContractSummaryCache, Domain.Entities.ContractSummary>()
//                .ConstructUsing(x => new Domain.Entities.ContractSummary())
//                .ForMember(dst => dst.ProcessId, src => src.MapFrom(s => s.ProcessId))
//                .ForMember(dst => dst.VoId, src => src.MapFrom(s => s.VoId))
//                .ForMember(dst => dst.ContractSummaryId, src => src.MapFrom(s => s.ContractSummaryId))
//                .ForMember(dst => dst.ArchivedContractSummaryId, src => src.MapFrom(s => s.ArchivedContractSummaryId))
//                .ForMember(dst => dst.FileName, src => src.MapFrom(s => s.FileName))
//                .ForMember(dst => dst.Request, src => src.MapFrom(s => JsonConvert.SerializeObject(s.RequestToLig)))
//                .ForMember(dst => dst.Response, src => src.MapFrom(s => s.ResponseFromLig))
//                .ForMember(dst => dst.Callback, src => src.MapFrom(s => s.ResponseFromLigCallback))
//                .ForMember(dst => dst.Created, src => src.MapFrom(s => s.Created)) // if we use MapFrom(s => DateTime.Now) => causing automapper error
//                .ForMember(dst => dst.ArhivedDate, src => src.MapFrom(s => s.ArhivedDate))
//                .ForMember(dst => dst.CallbackDate, src => src.MapFrom(s => s.CallbackDate))
//                .ForMember(dst => dst.Context, src => src.MapFrom(s => JsonConvert.SerializeObject(s.Context)))
//                .ReverseMap()
//                .ForMember(dst => dst.ProcessId, src => src.MapFrom(s => s.ProcessId))
//                .ForMember(dst => dst.VoId, src => src.MapFrom(s => s.VoId))
//                .ForMember(dst => dst.ContractSummaryId, src => src.MapFrom(s => s.ContractSummaryId))
//                .ForMember(dst => dst.ArchivedContractSummaryId, src => src.MapFrom(s => s.ArchivedContractSummaryId))
//                .ForMember(dst => dst.FileName, src => src.MapFrom(s => s.FileName))
//                .ForMember(dst => dst.RequestToLig, src => src.MapFrom(s => JsonConvert.DeserializeObject<Models.ContractSummaryRequestModel>(s.Request)))
//                .ForMember(dst => dst.ResponseFromLig, src => src.MapFrom(s => s.Response))
//                .ForMember(dst => dst.ResponseFromLigCallback, src => src.MapFrom(s => s.Callback))
//                .ForMember(dst => dst.Created, src => src.MapFrom(s => s.Created))
//                .ForMember(dst => dst.ArhivedDate, src => src.MapFrom(s => s.ArhivedDate))
//                .ForMember(dst => dst.CallbackDate, src => src.MapFrom(s => s.CallbackDate))
//                .ForMember(dst => dst.Context, src => src.MapFrom(s => JsonConvert.DeserializeObject<OperationContextTyped<CsProcess>>(s.Context)))
//                .ForAllOtherMembers(x => x.Ignore());
//        }
//    }
// }