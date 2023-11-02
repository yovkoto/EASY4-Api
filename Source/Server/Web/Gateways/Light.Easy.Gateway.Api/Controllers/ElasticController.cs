using System;

namespace Light.Easy.Web.Log.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Gateway.Domain.ElasticSearch;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Nest;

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
        public async Task<IActionResult> GetRenderedMessagesForKibana([FromBody]KibanaRequestModel model)
        {
            var searchDescriptor = new SearchDescriptor<object>()
                .From(model.Paging.Start)
                .Size(model.Paging.PageSize)
                .Sort(sort => sort.Descending("@timestamp"))
                .Query(q => q
                    .Bool(b => b
                        .Should(
                            sh => sh.MatchPhrase(m => m.Field("e.RenderedMessage").Query("Kibana")),
                            sh => sh.MatchPhrase(m => m.Field("e.RenderedMessage").Query("Kibana id"))
                        )
                    )
                );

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
                            sh => sh.MatchPhrase(m => m.Field("e.RenderedMessage").Query(model.Needle))
                        )
                    ));
            }

            var searchResponse = await this.elasticClient.SearchAsync<object>(searchDescriptor);

            var customResponse = searchResponse.Documents.Select(doc =>
            {
                dynamic dynamicDoc = doc;
                return new KibanaResponseModel
                {
                    Timestamp = dynamicDoc?["@timestamp"],
                    RenderedMessage = dynamicDoc?["e"]["RenderedMessage"],
                    Level = dynamicDoc?["e"]["Level"],
                    Application = dynamicDoc?["e"]["Properties"]["Application"],
                    XForwardedFor = dynamicDoc?["e"]["Properties"]["X-Forwarded-For"],
                    RequestPath = dynamicDoc?["e"]["Properties"]["RequestPath"],
                    ParentId = dynamicDoc?["e"]["Properties"]["ParentId"],
                    EnvName = dynamicDoc?["e"]["Properties"]["EnvName"],
                    Username = dynamicDoc?["e"]["Properties"]["Username"],
                    SpanId = dynamicDoc?["e"]["Properties"]["SpanId"],
                    SourceContext = dynamicDoc?["e"]["Properties"]["SourceContext"],
                    ConnectionId = dynamicDoc?["e"]["Properties"]["ConnectionId"],
                    RequestId = dynamicDoc?["e"]["Properties"]["RequestId"],
                    ActionId = dynamicDoc?["e"]["Properties"]["ActionId"],
                    TraceId = dynamicDoc?["e"]["Properties"]["TraceId"],
                    ActionName = dynamicDoc?["e"]["Properties"]["ActionName"],
                    MachineName = dynamicDoc?["e"]["Properties"]["MachineName"],
                    Original = dynamicDoc?["event"]["original"],
                };
            }).ToList();

            var result = new
            {
                data = customResponse,
                paging = new { start = model.Paging.Start.ToString(), pageSize = model.Paging.PageSize.ToString(), all = searchResponse.Documents.Count.ToString() }
            };

            return this.Ok(result);
        }
    }
}