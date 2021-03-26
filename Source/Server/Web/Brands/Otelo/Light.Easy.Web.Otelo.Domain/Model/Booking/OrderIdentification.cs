namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Newtonsoft.Json;

    public class OrderIdentification
    {
        public string url { get; set; }

        [JsonProperty("action_id")]
        public string actionId { get; set; }

        [JsonProperty("ident_provider")]
        public string identProvider { get; set; }
    }
}
