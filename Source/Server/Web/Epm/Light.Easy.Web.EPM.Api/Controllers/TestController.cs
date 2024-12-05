// #if DEBUG // TODO: add #if DEBUG back
namespace Light.Easy.Web.EPM.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class TestController : EasyBaseController
    {
        private IBrandApiService brandApiService;
        private readonly ILogger logger;

        public TestController(IBrandApiService brandApiService, ILogger<TestController> logger)
            : base()
        {
            this.brandApiService = brandApiService;
            this.logger = logger;
        }

        [HttpGet]
        public object Get()
        {
            return new { msg = "hi" };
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
        ///
        /// </summary>
        /// <param name="model"></param>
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
}
//#endif