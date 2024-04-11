namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Newtonsoft.Json;

    public class RemoveOption
    {
        [JsonProperty("tariffoption_id")]
        public string OptionId { get; set; }

        [JsonProperty("void")]
        public string VoId { get; set; }
    }
}
