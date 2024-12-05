// #if DEBUG // TODO: add #if DEBUG back
namespace Light.Easy.Web.EPM.Api.Controllers
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using MongoDB.Driver;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class TestController : EasyBaseController
    {
        private readonly IBrandApiService brandApiService;
        private readonly ILogger logger;
        private readonly IMongoService mongoService;

        public TestController(IBrandApiService brandApiService, ILogger<TestController> logger, IMongoService mongoService)
            : base()
        {
            this.brandApiService = brandApiService;
            this.logger = logger;
            this.mongoService = mongoService;
        }

        [AllowAnonymous]
        [HttpGet("[action]/{id}")]
        public async Task<ActionResult> MongoRead(Guid id)
        {
            var list = await this.mongoService.GetAsync<MongoTest>(Builders<MongoTest>.Filter.Eq(x => x.Id, id));
            return this.Ok(list.FirstOrDefault());
        }

        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<ActionResult> MongoWrite()
        {
            var entity = new MongoTest() { Id = Guid.NewGuid() };
            await this.mongoService.AddAsync(entity);
            return this.Ok(entity);
        }

        [HttpGet("[action]")]
        public object Logging()
        {
            this.logger.LogDebug("Kyci: Test LogDebug.");

            this.logger.LogTrace("Kyci: Test LogTrace.");

            this.logger.LogInformation("Kyci: Test LogInformation.");

            this.logger.LogInformation("{Name}: {LogMsg}", "Kyci", "Test LogInformation with placeholders.");

            return new { msg = "Logs send." };
        }

        /// <summary>
        /// Just test.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
        [HttpPost]
        [Route("~/test/run")]
        public async Task<IActionResult> Run(OperationContextTyped<OrderInitiateDTO> model)
        {
            return await EasyWrapper<TestAccountDTO>.RunAutoAsync<ApiResponse<TestAccountDTO>, OperationContextTyped<OrderInitiateDTO>>(
                async () =>
                {
                    return (ApiResponse<TestAccountDTO>)await this.brandApiService.RunAsync<ApiResponse<TestAccountDTO>, TestAccountDTO>(new ApiRequest()
                    {
                        Headers = new System.Collections.Generic.Dictionary<string, string>()
                    {
                        { Constants.Security.Authorization, "Bearer XXX" }
                    },
                        Url = string.Empty
                    });
                },
                null,
                null);
        }

        public class TestAccountDTO
        {
            public TestAccountDTO()
            {
            }

            public string Id { get; set; }

            public string Name { get; set; }
        }
    }

    internal class MongoTest 
    {
        public Guid Id { get; set; }
    }
}

// #endif