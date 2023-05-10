namespace Light.Easy.Domain.Common.Utils.Mongo
{
    using System;
    using System.Threading.Tasks;

    public interface IMongoService
    {
        Task Log(string connectionString, MongoLogEntityWrapper[] mongoEntities);

        Task<MongoLogEntity> GetEntity(string connectionString, string collectionName, string id);
    }
}
