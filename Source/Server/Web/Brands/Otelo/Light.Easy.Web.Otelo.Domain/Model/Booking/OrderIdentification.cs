namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Newtonsoft.Json;

    public class OrderIdentification
    {
        public string Url { get; set; }

        [JsonProperty("action_id")]
        public string ActionId { get; set; }

        [JsonProperty("ident_provider")]
        public string IdentProvider { get; set; }
    }
}
