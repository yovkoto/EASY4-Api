//namespace Light.Easy.Osf.BusinessLogic.Profiles
//{
//    using AutoMapper;
//    using Domain.ContractSummaryModels;
//    using Domain.Extensions;
//    using LigReference;
//    using static Light.Easy.Domain.Common.Constants;

//    public class ContractSummaryCacheResolver : ITypeConverter<ConfirmSummaryRequestModel, ContractSummaryCache>
//    {
//        public ContractSummaryCache Convert(ConfirmSummaryRequestModel source, ContractSummaryCache destination, ResolutionContext context)
//        {
//            if (destination == null)
//            {
//                destination = new ContractSummaryCache(source.ContractSummaryId);
//            }

//            if (destination.RequestToLig != null)
//            {
//                KommunikationsKonfiguration communicationConfig = destination.RequestToLig.CommunicationConfiguration.DeserializeFromXmlString<KommunikationsKonfiguration>();
//                communicationConfig.archiv = true; // confirm the CS request we send earlyear
//                communicationConfig.kommunikationDurchfuehren = false; // TODO WE SET THIS CAUSE WE DONT WANT CALLBACK IN COFIRMATION (ARHIVATION) BUT NOT WORKING

//                Domain.DocumentModels.cs cs = destination.RequestToLig.Cs.DeserializeFromXmlString<Domain.DocumentModels.cs>();

//                foreach (var order in source.Orders)
//                {
//                    if (order.BrandId == BrandKeys.Vodafone)
//                    {
//                        cs.MobilePostPaid.OrderNumber = order.OrderNumber;
//                    }
//                    else if (order.BrandId == BrandKeys.Cable)
//                    {
//                        // TODO: SUPPORT MULTIPLE CABLE ORDERS HERE NOT ONLY FIRST
//                        cs.Cable[0].OrderNumber = order.OrderNumber;
//                    }
//                    else if (order.BrandId == BrandKeys.Dsl)
//                    {
//                        cs.FixedNet.OrderNumber = order.OrderNumber;
//                    }
//                }

//                destination.RequestToLig.CommunicationConfiguration = communicationConfig.SerializeToXmlString();
//                destination.RequestToLig.Cs = cs.SerializeToXmlString();
//            }

//            return destination;
//        }
//    }

//    public class ConfirmSummaryProfile : Profile
//    {
//        public ConfirmSummaryProfile()
//        {
//            this.CreateMap<ContractSummaryCache, ConfirmSummaryResponseModel>();

//            this.CreateMap<ConfirmSummaryRequestModel, ContractSummaryCache>()
//                .ConvertUsing<ContractSummaryCacheResolver>();
//        }
//    }
//}
