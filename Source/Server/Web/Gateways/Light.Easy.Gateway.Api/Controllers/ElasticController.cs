namespace Light.Easy.Web.Log.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Gateway.Domain.ElasticSearch;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Nest;
    using Newtonsoft.Json.Linq;

    [ApiController]
    [AllowAnonymous]
    [Route("[controller]")]
    public class ElasticController : Controller
    {
        private readonly IElasticClient elasticClient;

        public ElasticController(IElasticClient elasticClient)
        {
            this.elasticClient = elasticClient;
        }

        [HttpGet("get/osf-logs")]
        public async Task<IEnumerable<object>> GetOsfLogs(int size = 10)
        {
            var searchDescriptor = new SearchDescriptor<object>()
                .Size(size)
                .Sort(sort => sort.Descending("@timestamp"))
                .Query(q => q
                    .Wildcard(w => w
                        .Field("e.Properties.MachineName")
                        .Value("*osf*")));

            var searchResponse = await this.elasticClient.SearchAsync<object>(searchDescriptor);

            return searchResponse.Documents;
        }

        [HttpGet("gets/{operationId}")]
        public async Task<IEnumerable<object>> GetRenderedMessage(
            string operationId,
            string level = "",
            int size = 10)
        {
            var searchDescriptor = new SearchDescriptor<object>()
                .Size(size)
                .Sort(sort => sort.Descending("@timestamp"))
                .Query(q => q
                    .Bool(b => b
                        .Should(
                            sh => sh
                            .Match(m => m
                                .Field("RenderedMessageJson.Response.process_id")
                                .Query(operationId)),
                            sh => sh
                            .Match(m => m
                                .Field("RenderedMessageJson.operationId")
                                .Query(operationId)))));

            if (!string.IsNullOrEmpty(level))
            {
                searchDescriptor.PostFilter(pf => pf
                    .Term(t => t
                        .Field("e.Level.keyword")
                        .Value(level)));
            }

            var searchResponse = await this.elasticClient.SearchAsync<object>(searchDescriptor);

            return searchResponse.Documents;
        }

        [HttpGet("get/kibana/{kId}")]
        public async Task<IEnumerable<object>> GetRenderedMessageForKibanaId(
            string kId,
            string level = "",
            int size = 10)
        {
            var searchDescriptor = new SearchDescriptor<object>()
                .Size(size)
                .Sort(sort => sort.Descending("@timestamp"))
                .Query(q => q
                    .MatchPhrase(mp => mp
                        .Field("e.RenderedMessage")
                        .Query($"Kibana id {kId}")));

            if (!string.IsNullOrEmpty(level))
            {
                searchDescriptor.PostFilter(pf => pf
                    .Term(t => t
                        .Field("e.Level.keyword")
                        .Value(level)));
            }

            var searchResponse = await this.elasticClient.SearchAsync<object>(searchDescriptor);

            return searchResponse.Documents;
        }

        [HttpPost("get/all/kibana")]
        public async Task<IActionResult> GetRenderedMessagesForKibana([FromBody] KibanaRequestModel model)
        {
            var searchDescriptor = new SearchDescriptor<object>()
                .From(model.Paging.Start)
                .Size(model.Paging.PageSize)
                .Sort(sort => sort.Descending("@timestamp"))
                .Query(q => q
                    .Bool(b => b
                        .Should(
                            sh => sh.MatchPhrase(m => m.Field("e.RenderedMessage").Query("Kibana")),
                            sh => sh.MatchPhrase(m => m.Field("e.RenderedMessage").Query("Kibana id")))));

            if (!string.IsNullOrEmpty(model.Level))
            {
                searchDescriptor.PostFilter(pf => pf
                    .Term(t => t
                        .Field("e.Level.keyword")
                        .Value(model.Level)));
            }

            if (!string.IsNullOrEmpty(model.Needle))
            {
                searchDescriptor.Query(q => q
                    .Bool(b => b
                        .Should(
                            sh => sh.MatchPhrase(m => m.Field("e.RenderedMessage").Query(model.Needle)))));
            }

            var searchResponse = await this.elasticClient.SearchAsync<object>(searchDescriptor);

            var customResponse = searchResponse.Documents.Select(doc =>
            {
                var jObject = JObject.FromObject(doc);

                return new KibanaResponseModel
                {
                    Timestamp = jObject?["@timestamp"]?.ToString(),
                    RenderedMessage = jObject?["e"]["RenderedMessage"]?.ToString(),
                    Level = jObject?["e"]["Level"]?.ToString(),
                    Application = jObject?["e"]["Properties"]["Application"]?.ToString(),
                    XForwardedFor = jObject?["e"]["Properties"]["X-Forwarded-For"]?.ToString(),
                    RequestPath = jObject?["e"]["Properties"]["RequestPath"]?.ToString(),
                    ParentId = jObject?["e"]["Properties"]["ParentId"]?.ToString(),
                    EnvName = jObject?["e"]["Properties"]["EnvName"]?.ToString(),
                    Username = jObject?["e"]["Properties"]["Username"]?.ToString(),
                    SpanId = jObject?["e"]["Properties"]["SpanId"]?.ToString(),
                    SourceContext = jObject?["e"]["Properties"]["SourceContext"]?.ToString(),
                    ConnectionId = jObject?["e"]["Properties"]["ConnectionId"]?.ToString(),
                    RequestId = jObject?["e"]["Properties"]["RequestId"]?.ToString(),
                    ActionId = jObject?["e"]["Properties"]["ActionId"]?.ToString(),
                    TraceId = jObject?["e"]["Properties"]["TraceId"]?.ToString(),
                    ActionName = jObject?["e"]["Properties"]["ActionName"]?.ToString(),
                    MachineName = jObject?["e"]["Properties"]["MachineName"]?.ToString(),
                    Original = jObject?["event"]["original"]?.ToString()
                };
            });

            var result = new
            {
                data = customResponse,
                paging = new { start = model.Paging.Start.ToString(), pageSize = model.Paging.PageSize.ToString(), all = searchResponse.Documents.Count.ToString() }
            };

            return this.Ok(result);
        }
    }
}