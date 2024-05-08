namespace Light.Easy.Web.Cron.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Route("[controller]")]
    [ApiController]
    public class ClearController : ControllerBase
    {
        private readonly ILogger<ClearController> logger;
        private readonly IMongoService mongoService;

        public ClearController(ILogger<ClearController> logger, IMongoService mongoService)
        {
            this.logger = logger;
            this.mongoService = mongoService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> NbaMongo()
        {
            await this.mongoService.DropAsync<RankedResult>();

            this.logger.LogDebug($"Nba mongo data cleared successfully on {DateTime.Now:MM-dd-yyyy-HH-mm-ss}");
            return this.Ok();
        }
    }
}
