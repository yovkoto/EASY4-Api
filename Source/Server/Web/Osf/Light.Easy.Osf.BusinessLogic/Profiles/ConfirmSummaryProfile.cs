namespace Light.Easy.Osf.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Osf.Domain.ContractSummaryModels;

    public class ConfirmSummaryProfile : Profile
    {
        public ConfirmSummaryProfile()
        {
            this.CreateMap<Domain.Entities.ContractSummary, ConfirmSummaryResponseModel>();

            // this.CreateMap<ConfirmSummaryRequestModel, ContractSummaryCache>()
            //    .ConvertUsing<ContractSummaryCacheResolver>();
        }
    }
}
