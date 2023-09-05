namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Models;
    using MongoDB.Driver;
    using Newtonsoft.Json.Linq;

    public interface IMongoService
    {
        Task Log(MongoLogEntityWrapper[] mongoEntities);

        Task<EasyList<MongoLogEntity>> GetEntities(string collectionName, string id);

        Task<MongoLogEntity> GetEntity(string collectionName, string id);

        Task SaveEntity<T>(T mongoEntities);

        Task<IList<T>> GetEntities<T>();

        IMongoCollection<T> GetCollection<T>();
    }
}