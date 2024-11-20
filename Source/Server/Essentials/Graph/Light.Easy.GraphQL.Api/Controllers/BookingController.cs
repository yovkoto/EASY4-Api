namespace Light.Easy.GraphQL.Api.Controllers
{
    using HotChocolate.Execution;
    using Microsoft.AspNetCore.Mvc;
    using static HotChocolate.ErrorCodes;

    [ApiController]
    [Route("[controller]")]
    public class EpmController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<EpmController> _logger;

        private readonly IRequestExecutor executor;

        public EpmController(IRequestExecutorResolver executorResolver) //, IRequestExecutor executor)
        {
            this.executor = executorResolver.GetRequestExecutorAsync().Result; ;// executor;
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] GraphQLQuery query)//string query)
        {
            // var result = await this.executor.ExecuteAsync(query);

            var result = await executor.ExecuteAsync(query.Query);

            return Ok(result);
        }

        public class GraphQLQuery
        {
            public string Query { get; set; }
            public string? OperationName { get; set; }
            public Dictionary<string, object>? Variables { get; set; }
        }
    }
}
