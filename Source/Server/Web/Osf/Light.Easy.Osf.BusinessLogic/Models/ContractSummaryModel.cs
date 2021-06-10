using Light.Easy.Osf.BusinessLogic.Abstractions;
using Light.Easy.Osf.Domain.DocumentModels;
using LigReference;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Osf.BusinessLogic.Models
{
    public class ContractSummaryModel
    {
        public LigDataModel Lig { get; set; }

        public KommunikationsKonfiguration communicationConfiguration { get; set; }

        public KommunikationsAuftrag communicationOrder { get; set; }

        public List<string> DebugInformation { get; set; } = new List<string>();

        public cs cs { get; set; }
    }
}
