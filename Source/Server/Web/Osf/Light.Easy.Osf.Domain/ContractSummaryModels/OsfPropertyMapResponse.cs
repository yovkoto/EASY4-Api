namespace Light.Easy.Osf.Domain.ContractSummaryModels
{
    using System;

    using Newtonsoft.Json;

    public class OsfPropertyMapModel
    {
        [JsonProperty("targetId")]
        public string TargetId { get; set; }

        [JsonProperty("targetTypeId")]
        public long TargetTypeId { get; set; }

        [JsonProperty("sourceId")]
        public string SourceId { get; set; }

        [JsonProperty("sourceTypeId")]
        public long SourceTypeId { get; set; }

        [JsonProperty("csType")]
        public long CsType { get; set; }

        [JsonProperty("created")]
        public DateTimeOffset Created { get; set; }

        [JsonProperty("changed")]
        public DateTimeOffset Changed { get; set; }

        [JsonProperty("id")]
        public long Id { get; set; }
    }
}
