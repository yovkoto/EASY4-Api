namespace Light.Easy.Web.Log.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Nest;
    using System;

    [ApiController]
    [Route("[controller]")]
    public class ElasticController : Controller
    {
        //no config for prod ELS in the appsettings
        private readonly IElasticClient elasticClient;

        public ElasticController(IElasticClient elasticClient)
        {
            this.elasticClient = elasticClient;
        }

        [AllowAnonymous]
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

        [AllowAnonymous]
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
                    .MatchPhrase((mp => mp
                        .Field("e.RenderedMessage")
                        .Query(($"Kibana id {kId}")))));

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

        [AllowAnonymous]
        [HttpGet("get/all/kibana")]
        public async Task<IActionResult> GetRenderedMessagesForKibana(
            string level = "",
            int paginationStart = 0,
            int paginationEnd = 10,
            int pageSize = 10)

        {
            var searchDescriptor = new SearchDescriptor<object>()
                .From(paginationStart)
                .Size(paginationEnd)
                .Sort(sort => sort.Descending("@timestamp"))
                .Query(q => q
                    .Bool(b => b
                        .Should(
                            sh => sh.MatchPhrase(m => m.Field("e.RenderedMessage").Query("Kibana")),
                            sh => sh.MatchPhrase(m => m.Field("e.RenderedMessage").Query("Kibana id"))
                        )
                    )
                );

            if (!string.IsNullOrEmpty(level))
            {
                searchDescriptor.PostFilter(pf => pf
                    .Term(t => t
                        .Field("e.Level.keyword")
                        .Value(level)));
            }

            var searchResponse = await this.elasticClient.SearchAsync<object>(searchDescriptor);

            var result = new
            {
                data = searchResponse.Documents,
                paging = new { start = paginationStart, pageSize = pageSize, all = searchResponse.Documents.Count }
            };

            return Ok(result);
        }
    }
}
