namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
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
    using Newtonsoft.Json;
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
            return await EasyWrapper<MongoLogEntity>.RunAutoAsync<MongoLogEntity, object>(
                async () =>
            {
                return await this.mongoService.GetEntity(this.mongoConnectionString, entity, id);
            }, null, null);
        }

        [HttpGet("getProduct/{entity}/{id}")]
        public async Task<IActionResult> GetProductMongoInfo(string entity, string id)
        {
            return await EasyWrapper<CmSupportEntity>.RunAutoAsync<CmSupportEntity, object>(
                async () =>
            {
                var mongoConnectionString = this.configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
                return await this.mongoService.GetProductEntity(mongoConnectionString, entity, id);
            }, null, null);
        }

        [HttpGet("gateway/{entity}/{id}")]
        public async Task<IActionResult> GetAllMongoData(string entity, string id)
        {
            return await EasyWrapper<EasyList<MongoLogEntity>>.RunAutoAsync<EasyList<MongoLogEntity>, object>(
                async () =>
            {
                return await this.mongoService.GetEntities(this.mongoConnectionString, entity, id);
            }, null, null);
        }

        [HttpGet("changes/{entity}/{id}")]
        public async Task<IActionResult> GetChangesForEntity(string entity, string id)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
            {
                Assembly targetAssembly = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(assembly => assembly.GetTypes().Any(type => type.Name == entity)) ??
                        throw new EasyException(ErrorCodes.Internal.EntityNotFound);

                Type targetType = targetAssembly.GetTypes()
                    .FirstOrDefault(type => type.Name == entity) ??
                        throw new EasyException(ErrorCodes.Internal.EntityNotFound);

                EasyList<MongoLogEntity> allEntities = await this.mongoService.GetEntities(this.mongoConnectionString, entity, id);

                Type historyHelperType = typeof(HistoryHelper<>).MakeGenericType(targetType);
                MethodInfo compareRecordsMethod = historyHelperType.GetMethod("CompareRecords", BindingFlags.Public | BindingFlags.Static);
                object changedEntities = compareRecordsMethod.Invoke(null, new object[] { allEntities });

                return changedEntities;
            }, null,
                null);
        }


        [HttpGet("changesBOHistory/{entity}/{id}")]
        public async Task<IActionResult> GetChangesForEntityBackOfficeHistory(string entity, string id)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
                {
                    Assembly targetAssembly = AppDomain.CurrentDomain.GetAssemblies()
                        .FirstOrDefault(assembly => assembly.GetTypes().Any(type => type.Name == entity)) ??
                            throw new EasyException(ErrorCodes.Internal.EntityNotFound);

                    Type targetType = targetAssembly.GetTypes()
                        .FirstOrDefault(type => type.Name == entity) ??
                            throw new EasyException(ErrorCodes.Internal.EntityNotFound);

                    EasyList<MongoLogEntity> allEntities = await this.mongoService.GetEntities(this.mongoConnectionString, entity, id);

                    Type historyHelperType = typeof(HistoryHelper<>).MakeGenericType(targetType);
                    MethodInfo compareRecordsMethod = historyHelperType.GetMethod("CompareRecords", BindingFlags.Public | BindingFlags.Static);
                    object changedEntities = compareRecordsMethod.Invoke(null, new object[] { allEntities });
                    var res = new List<JObject>();

                    var casted = changedEntities as EasyList<EntityModel<AccountProperties>>;
                    foreach (var item in casted.Data)
                    {
                        JObject jsonObject = JObject.FromObject(item.EntityData);
                        jsonObject["created"] = item.TimeStamp;

                        try
                        {
                            var rawFound = allEntities.Data.Where(x => x.Timestamp == item.TimeStamp).FirstOrDefault();
                            if (rawFound == null)
                            {
                                throw new Exception("its null");
                            }

                            var unfilteredObject = JsonConvert.DeserializeObject<AccountProperties>(rawFound.EntityData);
                            jsonObject["changedByUsername"] = unfilteredObject.ChangedByUsername;
                            jsonObject["comment"] = unfilteredObject.Comment;
                        }
                        catch (Exception)
                        {
                            continue;
                        }

                        res.Add(jsonObject);
                    }

                    return res;
                }, null,
                null);
        }      
    }
}
