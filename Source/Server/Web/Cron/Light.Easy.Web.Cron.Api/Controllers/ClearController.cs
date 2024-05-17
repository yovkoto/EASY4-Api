namespace Light.Easy.Web.Cron.Api.Controllers
{
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using MongoDB.Driver;
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]")]
    [ApiController]
    public class ClearController : ControllerBase
    {
        private readonly ILogger<ClearController> logger;
        private readonly IMongoService mongoService;
        private readonly IMonitoringService monitoringService;

        public ClearController(ILogger<ClearController> logger, IMongoService mongoService, IMonitoringService monitoringService)
        {
            this.logger = logger;
            this.mongoService = mongoService;
            this.monitoringService = monitoringService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> NbaMongo()
        {
            await this.mongoService.DropAsync<RankedResult>();

            this.logger.LogDebug($"Nba mongo data cleared successfully on {DateTime.Now:MM-dd-yyyy-HH-mm-ss}");
            return this.Ok();
        }

        [HttpGet("availability-mongo")]
        public async Task<IActionResult> TmpAvailabilityMongo()
        {
            var mongoFilter =
                Builders<MongoBase>.Filter.Lt("_timestamp", DateTime.Now.Subtract(TimeSpan.FromDays(14)));

            var entity = (await this.mongoService.FilterAsync(mongoFilter)).FirstOrDefault();
            if (entity != null)
            {
                throw new EasyException(ErrorCodes.Mongo.EntityNotFound);
            }

            await this.mongoService.DeleteAsync<MongoBase>(entity.Id);
            await this.monitoringService.Log(new Log.Domain.Models.MonitoringModel
            {
                Container = "cron",
                Username = "cron",
                Status = EMonitoringStatus.Ok,
                Type = EMonitoringType.Info,
                Code = "0xCron",
                Text = "Log from Cron MS",
            });

            return this.Ok();
        }
    }
}
