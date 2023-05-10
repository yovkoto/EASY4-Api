namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Utils.Mongo;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [AuthorizeRoles(Roles.PortalAdministrator)]

    public class HistoryController : EasyBaseController
    {
        private readonly IConfiguration configuration;
        private readonly IMongoService mongoService;

        public HistoryController(IConfiguration configuration, IMongoService mongoService)
        {
            this.configuration = configuration;
            this.mongoService = mongoService;
        }

        [HttpGet("get/{entity}/{id}")]
        public async Task<IActionResult> GetMongoInfo(string entity, string id)
        {
            return await EasyWrapper<MongoLogEntity>.RunAutoAsync<MongoLogEntity, object>(async () =>
            {
                var mongoConnectionString = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
                return await this.mongoService.GetEntity(mongoConnectionString, entity, id);
            }, null, null);
        }
    }
}
