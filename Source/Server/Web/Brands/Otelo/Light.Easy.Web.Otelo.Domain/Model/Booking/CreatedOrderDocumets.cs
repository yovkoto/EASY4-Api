namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Newtonsoft.Json;

    public class CreatedContractDocumets
    {
        public bool Contract { get; set; }

        [JsonProperty("contract_summary")]
        public bool ContractSummary { get; set; }
    }
}
