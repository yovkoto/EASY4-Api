namespace Light.Easy.Ds.Domain.Model
{
    using Newtonsoft.Json;

    public class DsBridgeRequest
    {
        [JsonProperty("fileName")]
        public string FileName { get; set; }

        [JsonProperty("base64String")]
        public string Content { get; set; }
    }
}
