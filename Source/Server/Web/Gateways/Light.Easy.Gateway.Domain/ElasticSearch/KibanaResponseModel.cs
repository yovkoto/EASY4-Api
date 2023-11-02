namespace Light.Easy.Gateway.Domain.ElasticSearch
{
    public class KibanaResponseModel
    {
        public string Timestamp { get; set; }

        public string RenderedMessage { get; set; }

        public string Level { get; set; }

        public string Application { get; set; }

        public string XForwardedFor { get; set; }

        public string RequestPath { get; set; }

        public string ParentId { get; set; }

        public string EnvName { get; set; }

        public string Username { get; set; }

        public string SpanId { get; set; }

        public string SourceContext { get; set; }

        public string ConnectionId { get; set; }

        public string RequestId { get; set; }

        public string ActionId { get; set; }

        public string TraceId { get; set; }

        public string ActionName { get; set; }

        public string MachineName { get; set; }

        public string Original { get; set; }
    }
}
