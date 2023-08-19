namespace Light.Easy.Web.Log.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Log.Domain.ElasticSearch;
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
                .Query(q =>
                    q.Match(m => m.Query(processId))));
            if (!response.IsValid)
                throw new EasyException(ErrorCodes.Internal.ApiError);

            IReadOnlyCollection<object> docs = response.Documents;
            return docs;
        }

        [AllowAnonymous]
        [HttpPost("range/date")]
        public async Task<IEnumerable<object>> GetDateRange([FromBody] RangePeriod rangePeriod, int size = 10)
        {
            var response = await this.elasticClient.SearchAsync<object>(s => s
                .Size(size)
                .Query(q =>
                    q.DateRange(d => d
                        .Field("@timestamp")
                        .GreaterThanOrEquals(rangePeriod.StartDate)
                        .LessThanOrEquals(rangePeriod.EndDate))));

            if (!response.IsValid)
                throw new EasyException(ErrorCodes.Internal.ApiError);

            IReadOnlyCollection<object> docs = response.Documents;
            return docs;
        }

        [AllowAnonymous]
        [HttpPost("getlogs/{processId}")]
        public async Task<IEnumerable<object>> GetLogs([FromBody] RangePeriod rangePeriod, int processId, int size = 10)
        {
            var response = await this.elasticClient.SearchAsync<object>(s => s
                .Size(size)
                .Query(q =>
                    q.Bool(b => b
                        .Must(
                            m =>
                            m.DateRange(d => d
                                .Field("@timestamp")
                                .GreaterThanOrEquals(rangePeriod.StartDate)
                                .LessThanOrEquals(rangePeriod.EndDate)) &&
                            m.Term(t => t
                                .Field("RenderedMessageJson.Response.process_id")
                                .Value(processId))))));

            if (!response.IsValid)
                throw new EasyException(ErrorCodes.Internal.ApiError);

            IReadOnlyCollection<object> docs = response.Documents;
            return docs;
        }
    }
}
