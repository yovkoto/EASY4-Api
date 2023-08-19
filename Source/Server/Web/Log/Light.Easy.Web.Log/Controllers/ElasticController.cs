namespace Light.Easy.Web.Log.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Web.Log.Domain.ElasticSearch;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Nest;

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
        [HttpGet("get")]
        public async Task<IEnumerable<object>> Get()
        {
            var response = await this.elasticClient.SearchAsync<object>();
            IReadOnlyCollection<object> docs = response.Documents;

            foreach (var keyValuePair in docs)
            {
            }

            return docs;
        }
    }
}
