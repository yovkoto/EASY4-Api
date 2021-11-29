namespace Light.Easy.Osf.BusinessLogic.Profiles
{
    using AutoMapper;
    using Domain.ContractSummaryModels;
    using Domain.Extensions;
    using LigReference;

    public class ContractSummaryCacheResolver : ITypeConverter<ConfirmSummaryRequestModel, ContractSummaryCache>
    {
        public ContractSummaryCache Convert(ConfirmSummaryRequestModel source, ContractSummaryCache destination, ResolutionContext context)
        {
            if (destination == null)
            {
                destination = new ContractSummaryCache(source.ContractSummaryId);
            }

            if (destination.RequestToLig != null)
            {
                KommunikationsKonfiguration communicationConfig = destination.RequestToLig.CommunicationConfiguration.DeserializeFromXmlString<KommunikationsKonfiguration>();
                communicationConfig.archiv = true;
                Domain.DocumentModels.cs cs = destination.RequestToLig.Cs.DeserializeFromXmlString<Domain.DocumentModels.cs>();

                foreach (var order in source.Orders)
                {
                    if (order.BrandId == "vf")
                    {
                        cs.MobilePostPaid.OrderNumber = order.OrderNumber;
                    }
                    else if (order.BrandId == "cable")
                    {
                        // TODO: SUPPORT MULTIPLE CABLE ORDERS HERE NOT ONLY FIRST
                        cs.Cable[0].OrderNumber = order.OrderNumber;
                    }
                    else if (order.BrandId == "dsl")
                    {
                        cs.FixedNet.OrderNumber = order.OrderNumber;
                    }
                }

                destination.RequestToLig.CommunicationConfiguration = communicationConfig.SerializeToXmlString();
                destination.RequestToLig.Cs = cs.SerializeToXmlString();
            }

            return destination;
        }
    }

    public class ConfirmSummaryProfile : Profile
    {
        public ConfirmSummaryProfile()
        {
            this.CreateMap<ContractSummaryCache, ConfirmSummaryResponseModel>();

            this.CreateMap<ConfirmSummaryRequestModel, ContractSummaryCache>()
                .ConvertUsing<ContractSummaryCacheResolver>();
        }
    }
}
