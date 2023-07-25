namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json.Linq;
    using static Light.Easy.Domain.Common.Constants;
    using static Light.Easy.Domain.Common.Roles;

    [Route("[controller]")]
    [AuthorizeRoles(PortalAdministrator, VB.BA)]

    public class HistoryController : EasyBaseController
    {
        private readonly IConfiguration configuration;
        private readonly IMongoService mongoService;
        private string mongoConnectionString;

        public HistoryController(IConfiguration configuration, IMongoService mongoService)
        {
            this.configuration = configuration;
            this.mongoService = mongoService;
            this.mongoConnectionString = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
        }

        [HttpGet("get/{entity}/{id}")]
        public async Task<IActionResult> GetMongoInfo(string entity, string id)
        {
            return await EasyWrapper<MongoLogEntity>.RunAutoAsync<MongoLogEntity, object>(async () =>
            {
                return await this.mongoService.GetEntity(mongoConnectionString, entity, id);
            }, null, null);
        }

        [HttpGet("gateway/{entity}/{id}")]
        public async Task<IActionResult> GetAllMongoData(string entity, string id)
        {
           return await EasyWrapper<EasyList<MongoLogEntity>>.RunAutoAsync<EasyList<MongoLogEntity>, object>(async () =>
           {
               return await this.mongoService.GetEntities(mongoConnectionString, entity, id);
           }, null, null);
        }

        [HttpGet("getaccountprops/{entity}/{voId}")]
        public async Task<IActionResult> GetAccountPropertiesMongoInfo(string entity, string voId)
        {
            return await EasyWrapper<EasyList<JObject>>.RunAutoAsync<EasyList<JObject>, object>(async () =>
            {
                var res = await this.mongoService.GetAccountPropertiesLog<AccountPropertiesDTO>(mongoConnectionString, entity, voId);
                return new EasyList<JObject>(res);
            }, null, null);
        }

        [HttpGet("changes/{entity}/{id}")]
        public async Task<IActionResult> GetChangesForEntity(string entity, string id)
        {
            return await EasyWrapper<EasyList<MongoLogEntity>>.RunAutoAsync<EasyList<MongoLogEntity>, object>(
                async () =>
            {
                EasyList<MongoLogEntity> allEntities = await this.mongoService.GetEntities(mongoConnectionString, entity, id);
                string fullClassName = "Light.Easy.Web.Am.Domain." + entity;

                Assembly accountAssembly = Assembly.Load("Light.Easy.Web.Am.Domain");
                Type targetType = accountAssembly.GetType("Light.Easy.Web.Am.Domain."+entity);

                if (targetType == null)
                    throw new EasyException(ErrorCodes.Internal.EntityNotFound);
                
                Type historyHelperType = typeof(HistoryHelper<>).MakeGenericType(targetType);
                MethodInfo compareRecordsMethod = historyHelperType.GetMethod("CompareRecords", BindingFlags.Public | BindingFlags.Static);
                compareRecordsMethod.Invoke(null, new object[] { allEntities });

                return allEntities;
            }, null,
                null);
        }
    }
}
