namespace Light.Easy.Web.Log.Controllers
{
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Light.Easy.Web.Log.Domain.ElasticSearch;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    [ApiController]
    [Route("[controller]")]
    public class ElasticController : Controller
    {
        private const string INDEX_NAME = "logstash-*";
        private readonly IElasticsearch elasticsearchService;

        public ElasticController(IElasticsearch elasticsearchService)
        {
            this.elasticsearchService = elasticsearchService;
        }

        [AllowAnonymous]
        [HttpGet("getlogs")]
        public async Task<List<ElasticsearchOutputMessage>> GetData()
        {
            string elasticReponseString = await this.elasticsearchService.GetKibanaData(INDEX_NAME, "50");
            ElasticSearchLogResponse elasticSearchLogResponseDeserialized = JsonConvert.DeserializeObject<ElasticSearchLogResponse>(elasticReponseString);

            List<ElasticsearchOutputMessage> renderedMessages = new List<ElasticsearchOutputMessage>();

            foreach (ElasticsearchLog renderedMessage in elasticSearchLogResponseDeserialized.ElastisearchHits.LogEntries)
            {
                ElasticsearchOutputMessage elasticsearchOutputMessage = new ElasticsearchOutputMessage
                {
                    Enviroment = renderedMessage.Source.E.Properties.EnvName,
                    Headers = renderedMessage.Source.RenderedMessage?.ResponseHeaders,
                    URL = renderedMessage.Source.RenderedMessage?.Url,
                    Method = renderedMessage.Source.RenderedMessage?.Method,
                    SourceContext = renderedMessage.Source.E.Properties?.SourceContext,
                    Exception = renderedMessage.Source.E.Properties?.Exception,
                    RenderedMessageJson = renderedMessage.Source.E.RenderedMessageJson
                };

                renderedMessages.Add(elasticsearchOutputMessage);
            }

            return renderedMessages;
        }
    }
}
