namespace Light.Easy.Gateway.Domain.ElasticSearch
{
    using System;

    public class ElasticsearchLogResponse
    {
        public class RangePeriod
        {
            public DateTime StartDate { get; set; }

            public DateTime EndDate { get; set; }
        }

        public class ElasticsearchSettings
        {
            public string Uri { get; set; }

            public string Username { get; set; }

            public string Password { get; set; }
        }

        /*[Serializable]
        public class ElasticSearchLogResponse
        {
            [JsonProperty("@timestamp")]
            public string Timestamp { get; set; }

            public List<string> Tags { get; set; }

            public RenderedMessageJson RenderedMessageJson { get; set; }

            public E E { get; set; }
        }

        public class RenderedMessageJson
        {
            public DateTime Ended { get; set; }

            public DateTime Started { get; set; }

            public string RequestHeaders { get; set; }

            public int Id { get; set; }

            public int HttpCode { get; set; }

            public string ResponseHeaders { get; set; }

            public string Method { get; set; }

            public DateTime Changed { get; set; }

            public string Username { get; set; }

            public string Url { get; set; }

            public string Container { get; set; }

            public Guid OperationId { get; set; }
        }

        public class E
        {
            public Properties Properties { get; set; }

            public string Timestamp { get; set; }

            public string Level { get; set; }

            public string RenderedMessage { get; set; }
        }

        public class Properties
        {
            public string SpanId { get; set; }

            public string MachineName { get; set; }

            public string XForwardedFor { get; set; }

            public string EnvName { get; set; }

            public string Application { get; set; }

            public string RequestPath { get; set; }

            public string RequestId { get; set; }

            public string TraceId { get; set; }

            public string SourceContext { get; set; }

            public string ConnectionId { get; set; }

            public Guid ActionId { get; set; }

            public string ActionName { get; set; }

            public string ParentId { get; set; }

            public string Username { get; set; }
        }*/
    }
}
