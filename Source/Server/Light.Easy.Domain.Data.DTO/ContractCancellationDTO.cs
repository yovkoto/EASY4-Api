namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;

    public class ContractTerminateDTO : BaseModelContext<string>, IContainsError
    {
        public string VoId { get; set; }

        [JsonProperty("termination_reason")]
        public string Reason { get; set; }

        [JsonProperty("termination_comment")]
        public string Comment { get; set; }
    }

    public class ContractDismissalDTO : BaseModelContext<string>, IContainsError
    {
        [JsonProperty("contract_id")]
        public string ContractId { get; set; }

        [JsonProperty("dismissal_reason")]
        public string Reason { get; set; }

        public string Comment { get; set; }

        [JsonProperty("dismissal_date")]
        public string DismissalDate { get; set; }
    }
}
