namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json.Linq;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IMongoService
    {
        Task Log(string connectionString, MongoLogEntityWrapper[] mongoEntities);
        Task<EasyList<MongoLogEntity>> GetEntities(string connectionString, string collectionName, string id);
        Task<MongoLogEntity> GetEntity(string connectionString, string collectionName, string id);
        Task<List<JObject>> GetAccountPropertiesLog<T>(string connectionString, string collectionName, string voId);

        Task<List<JObject>> GetAccountPropertiesMongoByVoid(string connectionString, string collectionName, string voId, bool fullObject);
    }
}
