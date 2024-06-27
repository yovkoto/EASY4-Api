namespace Light.Easy.Ds.Domain.Model
{
    using Light.Easy.Domain.Common.Attributes;
    using Newtonsoft.Json;

    public class DsBridgeRequest
    {
        [JsonProperty("filename")]
        public string FileName { get; set; }

        [JsonProperty("base64String")]
        [LogReduce]
        public string Content { get; set; }
    }
}
