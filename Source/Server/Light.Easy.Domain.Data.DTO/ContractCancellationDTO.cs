using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Data.DTO
{
    public class ContractTerminateDTO : BaseModelContext<string>, IContainsError
    {
        public string @void { get; set; }

        [JsonProperty("termination_reason")]
        public string reason { get; set; }

        [JsonProperty("termination_comment")]
        public string comment { get; set; }
    }

    public class ContractDismissalDTO : BaseModelContext<string>, IContainsError
    {
        [JsonProperty("contract_id")]
        public string contractId { get; set; }

        [JsonProperty("dismissal_reason")]
        public string reason { get; set; }

        public string comment { get; set; }

        [JsonProperty("dismissal_date")]
        public string dismissalDate { get; set; }
    }
}
