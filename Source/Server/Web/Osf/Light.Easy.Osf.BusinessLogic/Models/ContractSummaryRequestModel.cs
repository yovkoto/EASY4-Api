namespace Light.Easy.Osf.BusinessLogic.Models
{
    using Light.Easy.Osf.Domain.Extensions;
    using LigReference;

    public class ContractSummaryRequestModel
    {
        public string CommunicationConfiguration { get; set; }

        public string CommunicationOrder { get; set; }

        public string Cs { get; set; }

        public ContractSummaryModel ToContractSummaryModel()
        {
            return new ContractSummaryModel()
            {
                cs = this.Cs.DeserializeFromXmlString<Domain.DocumentModels.cs>(),
                communicationConfiguration = this.CommunicationConfiguration.DeserializeFromXmlString<KommunikationsKonfiguration>(),
                communicationOrder = this.CommunicationOrder.DeserializeFromXmlString<KommunikationsAuftrag>()
            };
        }

        public static ContractSummaryRequestModel FromRequest(KommunikationsKonfiguration communicationConfiguration, Domain.DocumentModels.cs cs, KommunikationsAuftrag communicationOrder)
        {
            return new ContractSummaryRequestModel()
            {
                Cs = cs.SerializeToXmlString(pretty: true),
                CommunicationConfiguration = communicationConfiguration.SerializeToXmlString(pretty: true),
                CommunicationOrder = communicationOrder.SerializeToXmlString(pretty: true)
            };
        }
    }
}
