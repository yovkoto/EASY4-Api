namespace Light.Easy.Domain.Common.Utils.Mongo
{
    using Newtonsoft.Json.Linq;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IMongoService
    {
        Task Log(string connectionString, MongoLogEntityWrapper[] mongoEntities);
        Task<List<MongoLogEntity>> GetEntities(string connectionString, string collectionName, string id);
        Task<MongoLogEntity> GetEntity(string connectionString, string collectionName, string id);
        Task<List<JObject>> GetAccountPropertiesLog<T>(string connectionString, string collectionName, string voId);
    }
}
