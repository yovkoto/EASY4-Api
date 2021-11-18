namespace Light.Easy.Osf.BusinessLogic.Models
{
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.DocumentModels;
    using LigReference;
    using System.Collections.Generic;

    public class ContractSummaryModel
    {
        public LigDataModel Lig { get; set; }

        public KommunikationsKonfiguration communicationConfiguration { get; set; }

        public KommunikationsAuftrag communicationOrder { get; set; }

        public List<string> DebugInformation { get; set; } = new List<string>();

        public cs cs { get; set; }
    }
}
