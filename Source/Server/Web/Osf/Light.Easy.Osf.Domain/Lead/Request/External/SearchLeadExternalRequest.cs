namespace Light.Easy.Osf.Domain.Lead.Request.External
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class SearchLeadExternalRequest
    {
        [JsonProperty("q")]
        public string Q { get; set; }

        public List<string> Fields { get; set; }

        [JsonProperty("sobjects")]
        public List<SObject> SObjects { get; set; }

        public string In { get; set; }
    }
}
