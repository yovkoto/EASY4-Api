using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    public class CreatedContractDocumets
    {
        public bool contract { get; set; }

        [JsonProperty("contract_summary")]
        public bool contractSummary { get; set; }
    }
}
