namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Models;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json.Linq;

    public interface IMongoService
    {
        Task Log(string connectionString, MongoLogEntityWrapper[] mongoEntities);

        Task<EasyList<MongoLogEntity>> GetEntities(string connectionString, string collectionName, string id);

        Task<MongoLogEntity> GetEntity(string connectionString, string collectionName, string id);

        Task<List<JObject>> GetAccountPropertiesLog<T>(string connectionString, string collectionName, string voId);

        Task<CmSupportEntity> GetProductEntity(string connectionString, string collectionName, string id);

        Task<List<JObject>> GetAccountPropertiesMongoByVoid(string connectionString, string collectionName, string voId, bool fullObject);

        Task SaveEntity<T>(string connectionString, T mongoEntities);

        Task<IList<T>> GetEntities<T>(string connectionString);
    }
}
