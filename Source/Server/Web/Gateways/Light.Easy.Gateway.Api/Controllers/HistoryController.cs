namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using MongoDB.Driver;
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

        public HistoryController(IConfiguration configuration,
            IMongoService mongoService)
        {
            this.configuration = configuration;
            this.mongoService = mongoService;
        }

        [HttpGet("get/{entity}/{id}")]
        public async Task<IActionResult> GetMongoInfo(string entity, string id)
        {
            return await EasyWrapper<MongoLogEntity>.RunAutoAsync<MongoLogEntity, object>(
                async () =>
            {
                return await this.mongoService.FindAsync<MongoLogEntity>(id);
            }, null, null);
        }

        [HttpGet("getProduct/{entity}/{id}")]
        public async Task<IActionResult> GetProductMongoInfo(string entity, string id)
        {
            return await EasyWrapper<CmSupportEntity>.RunAutoAsync<CmSupportEntity, object>(
                async () =>
            {
                return await this.GetProductEntity(id);
            }, null, null);
        }

        [HttpGet("gateway/{entity}/{id}")]
        public async Task<IActionResult> GetAllMongoData(string entity, string id)
        {
            return await EasyWrapper<EasyList<MongoLogEntity>>.RunAutoAsync<EasyList<MongoLogEntity>, object>(
                async () =>
            {
                return new EasyList<MongoLogEntity>(await this.mongoService.FilterAsync<MongoLogEntity>("_key", id));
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

                var allEntities = new EasyList<MongoLogEntity>(await this.mongoService.FilterAsync<MongoLogEntity>("_key", id));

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

                    var list = await this.mongoService.FilterLogAsync<AccountProperties, AccountPropertiesX>("_key", id);

                    var allEntities = new EasyList<MongoLogEntity>()
                    {
                        Data = list.Select(x => new MongoLogEntity()
                        {
                            Username = x.Username,
                            Timestamp = x.Timestamp,
                            State = x.State,
                            EntityData = x.EntityData
                        })
                    };

                    Type historyHelperType = typeof(HistoryHelper<>).MakeGenericType(targetType);
                    MethodInfo compareRecordsMethod = historyHelperType.GetMethod("CompareRecords", BindingFlags.Public | BindingFlags.Static);

                    object changedEntities = compareRecordsMethod.Invoke(null, new object[] { allEntities, true });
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

        private async Task<CmSupportEntity> GetProductEntity(string id)
        {
            CmSupportEntity result;

            try
            {
                var collection = await this.mongoService.GetCollectionAsync<CmSupportEntity>();

                if (collection == null)
                {
                    throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");
                }

                var filter = Builders<CmSupportEntity>.Filter.Eq(e => e.Key, id);

                result = await (await collection.FindAsync(filter)).FirstOrDefaultAsync();
            }
            catch (EasyException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new EasyException(ErrorCodes.Mongo.ServerUnavailable, "Server is unavailable");
            }

            if (result == null)
            {
                throw new EasyException(ErrorCodes.Mongo.EntityNotFound, "Entity was not found");
            }

            return result;
        }
    }
}
