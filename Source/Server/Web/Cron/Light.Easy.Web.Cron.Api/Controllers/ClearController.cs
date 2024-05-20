namespace Light.Easy.Web.Cron.Api.Controllers
{
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.AspNetCore.Authorization;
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

        [HttpGet("availability-mongo")]
        [AllowAnonymous]
        public async Task<IActionResult> TmpAvailabilityMongo()
        {
            var mongoFilter =
                Builders<Availability>.Filter.Lt("_timestamp", DateTime.Now.Subtract(TimeSpan.FromDays(14)));
            var urlBase = ContainerContext.Current.Configuration.Global.Containers.First(c => c.Key == Containers.Log).Url;

            var entities = await this.mongoService.FilterAsync(mongoFilter);

            foreach (var entity in entities)
            {
                await this.mongoService.DeleteAsync<Availability>(entity.Id);
            }

            var res = NetHelper.Run(new NetRequest
            {
                Url = NetPath.Combine(urlBase, "monitoring/log"),
                Method = System.Net.Http.HttpMethod.Post,
                Data = new Log.Domain.Models.MonitoringModel
                {
                    Container = "cron",
                    Username = "cron",
                    Status = EMonitoringStatus.Ok,
                    Type = EMonitoringType.Info,
                    Code = "0xCron",
                    Text = "Log from Cron MS",
                }
            });

            return this.Ok();
        }
    }
}
