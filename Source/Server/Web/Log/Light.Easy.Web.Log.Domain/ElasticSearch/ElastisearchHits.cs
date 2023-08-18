namespace Light.Easy.Web.Log.Domain.ElasticSearch
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    public class ElasticSearchLogResponse
    {
        [JsonProperty("took")]
        public int Took { get; set; }

        [JsonProperty("timed_out")]
        public bool TimedOut { get; set; }

        [JsonProperty("_shards")]
        public Shards Shards { get; set; }

        [JsonProperty("hits")]
        public ElastisearchHits ElastisearchHits { get; set; }
    }

    public class Shards
    {
        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("successful")]
        public int Successful { get; set; }

        [JsonProperty("skipped")]
        public int Skipped { get; set; }

        [JsonProperty("failed")]
        public int Failed { get; set; }
    }

    public class LogHitsResponse
    {
        [JsonProperty("hits")]
        public ElastisearchHits Hits { get; set; }
    }

    public class ElastisearchHits
    {
        [JsonProperty("total")]
        public Total Total { get; set; }

        [JsonProperty("max_score")]
        public double MaxScore { get; set; }

        [JsonProperty("hits")]
        public List<ElasticsearchLog> LogEntries { get; set; }
    }

    public class Total
    {
        [JsonProperty("value")]
        public int Value { get; set; }

        [JsonProperty("relation")]
        public string Relation { get; set; }
    }
}
