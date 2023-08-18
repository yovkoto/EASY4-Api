namespace Light.Easy.Web.Log.Domain.ElasticSearch
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;

    public class ElasticsearchLog
    {
        [JsonProperty("_index")]
        public string Index { get; set; }

        [JsonProperty("_type")]
        public string Type { get; set; }

        [JsonProperty("_id")]
        public string Id { get; set; }

        [JsonProperty("_score")]
        public double Score { get; set; }

        [JsonProperty("_source")]
        public Source Source { get; set; }
    }

    public class Source
    {
        [JsonProperty("@timestamp")]
        public DateTime Timestamp { get; set; }

        public List<string> Tags { get; set; }

        [JsonProperty("RenderedMessageJson")]
        public RenderedMessageJson RenderedMessage { get; set; }

        public E E { get; set; }
    }

    public class RenderedMessageJson
    {
        [JsonProperty("@timestamp")]
        public DateTime Ended { get; set; }

        public DateTime Started { get; set; }

        [JsonProperty("requestHeaders")]
        public string RequestHeaders { get; set; }

        public int Id { get; set; }

        [JsonProperty("httpCode")]
        public int HttpStatusCode { get; set; }

        [JsonProperty("responseHeaders")]
        public string ResponseHeaders { get; set; }

        public string Method { get; set; }

        public DateTime Changed { get; set; }

        public string Username { get; set; }

        public Response Response { get; set; }

        public string Url { get; set; }

        public string Container { get; set; }

        [JsonProperty("operationId")]
        public Guid OperationId { get; set; }
    }

    public class Response
    {
        [JsonProperty("possible_auto_topups")]
        public List<int> PossibleAutoTopups { get; set; }

        [JsonProperty("possible_single_topups")]
        public List<int> PossibleSingleTopups { get; set; }

        [JsonProperty("possible_single_topup_range")]
        public Dictionary<string, string> PossibleSingleTopupRange { get; set; }

        [JsonProperty("possible_auto_topup_range")]
        public Dictionary<string, string> PossibleAutoTopupRange { get; set; }
    }

    public class E
    {
        public Properties Properties { get; set; }

        public DateTime Timestamp { get; set; }

        public string Level { get; set; }

        [JsonProperty("RenderedMessage")]
        public string RenderedMessageJson { get; set; }
    }

    public class Properties
    {
        [JsonProperty("MachineName")]
        public string MachineName { get; set; }

        [JsonProperty("EnvName")]
        public string EnvName { get; set; }

        [JsonProperty("SourceContext")]
        public string SourceContext { get; set; }

        [JsonProperty("Application")]
        public string Application { get; set; }

        [JsonProperty("Exception")]
        public string Exception { get; set; }
    }
}
