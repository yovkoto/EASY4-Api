namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json.Linq;
    using static Light.Easy.Domain.Common.Roles;

    [Route("[controller]")]
    [AuthorizeRoles(Roles.PortalAdministrator, VB.BA)]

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

        [HttpGet("getProduct/{entity}/{id}")]
        public async Task<IActionResult> GetProductMongoInfo(string entity, string id)
        {
            return await EasyWrapper<MongoProductEntity>.RunAutoAsync<MongoProductEntity, object>(async () =>
            {
                var mongoConnectionString = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
                return await this.mongoService.GetProductEntity(mongoConnectionString, entity, id);
            }, null, null);
        }

        [HttpGet("gateway/{entity}/{id}")]
        public async Task<IActionResult> GetAllMongoData(string entity, string id)
        {
           return await EasyWrapper<EasyList<MongoLogEntity>>.RunAutoAsync<EasyList<MongoLogEntity>, object>(async () =>
           {
               string mongoConnectionString = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
               return await this.mongoService.GetEntities(mongoConnectionString, entity, id);
           }, null, null);
        }

        [HttpGet("getaccountprops/{entity}/{voId}")]
        public async Task<IActionResult> GetAccountPropertiesMongoInfo(string entity, string voId)
        {
            return await EasyWrapper<EasyList<JObject>>.RunAutoAsync<EasyList<JObject>, object>(async () =>
            {
                var mongoConnectionString = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
                var res = await this.mongoService.GetAccountPropertiesLog<AccountPropertiesDTO>(mongoConnectionString, entity, voId);
                return new EasyList<JObject>(res);
            }, null, null);
        }
    }
}
