namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Newtonsoft.Json;


    // public class ToupAuto : TopupAutoDTO
    // {
    //    [JsonProperty("")]
    //    [JsonConverter(typeof(StringEnumConverter))]
    //    public EToupupAutoType type { get; set; }
    // }

    public class TopupAutoUpdate
    {
        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("trigger")]
        public long Trigger { get; set; }
    }
}
