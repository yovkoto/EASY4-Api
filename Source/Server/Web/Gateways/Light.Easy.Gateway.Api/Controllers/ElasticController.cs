namespace Light.Easy.Web.Log.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Nest;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [Route("[controller]")]
    public class ElasticController : Controller
    {
        private readonly IElasticClient elasticClient;

        public ElasticController(IElasticClient elasticClient)
        {
            this.elasticClient = elasticClient;
        }

        [AllowAnonymous]
        [HttpGet("get/{processId}")]
        public async Task<IEnumerable<object>> Get(string processId, int size = 10)
        {
            var response = await this.elasticClient.SearchAsync<object>(s => s
                .Size(size)
                .Sort(sort => sort
                    .Descending("@timestamp"))
                .Query(q =>
                    q.Bool(b => b
                        .Should(sh =>
                            sh.Match(m => m
                                .Field("RenderedMessageJson.operationId")
                                .Query(processId)) ||
                            sh.Match(m => m
                                .Field("RenderedMessageJson.Response.process_id")
                                .Query(processId))))));

            if (!response.IsValid)
                throw new EasyException(ErrorCodes.Internal.ApiError);

            IReadOnlyCollection<object> docs = response.Documents;
            return docs;
        }
    }
}
