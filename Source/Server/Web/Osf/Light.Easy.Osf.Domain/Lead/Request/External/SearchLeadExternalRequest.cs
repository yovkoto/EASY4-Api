namespace Light.Easy.Osf.Domain.Lead.Request.External
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    public class SearchLeadExternalRequest
    {
        [JsonProperty("q")]
        public string Phone { get; set; }

        public List<string> Fields { get; set; }

        [JsonProperty("sobjects")]
        public List<SObject> SObjects { get; set; }

        public string In { get; set; }
    }
}
