namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Newtonsoft.Json;

    public class BEWprintRequestModel
    {
        [JsonProperty("retailer_id")]
        public string RetailerId { get; set; }

        [JsonProperty("bew_checkout_terms")]
        public bool BewCheckoutTerms { get; set; }

        [JsonProperty("data_handling_terms")]
        public bool DataHandlingTerms { get; set; }
    }
}
