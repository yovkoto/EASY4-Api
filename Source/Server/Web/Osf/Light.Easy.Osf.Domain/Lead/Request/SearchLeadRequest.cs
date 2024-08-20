namespace Light.Easy.Osf.Domain.Lead.Request
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;

    public class SearchLeadRequest
    {
        [JsonProperty("q")]
        public string Phone { get; set; }

        public List<string> Fields { get; set; }

        [JsonProperty("sobjects")]
        public List<SObject> SObjects { get; set; }

        //public ELeadSearchFieldType In { get; set; }
        public string In { get; set; }
    }
}
