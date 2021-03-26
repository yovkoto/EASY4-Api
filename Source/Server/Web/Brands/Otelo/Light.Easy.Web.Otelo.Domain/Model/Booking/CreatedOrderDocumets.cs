namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Newtonsoft.Json;

    public class CreatedContractDocumets
    {
        public bool contract { get; set; }

        [JsonProperty("contract_summary")]
        public bool contractSummary { get; set; }
    }
}
