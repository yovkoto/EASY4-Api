namespace Light.Easy.Web.Log.Domain.ElasticSearch
{
    public class ElasticsearchOutputMessage
    {
        public string Enviroment { get; set; }

        public string Method { get; set; }

        public string URL { get; set; }

        public string Headers { get; set; }

        public string SourceContext { get; set; }

        public string RenderedMessageJson { get; set; }

        public string Exception { get; set; }
    }
}
