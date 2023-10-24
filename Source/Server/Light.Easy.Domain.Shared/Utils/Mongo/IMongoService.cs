namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Models;
    using MongoDB.Driver;
    using Newtonsoft.Json.Linq;

    public interface IMongoService
    {
        Task Log(string connectionString, MongoLogEntityWrapper[] mongoEntities);

        Task<EasyList<MongoLogEntity>> GetEntities(string connectionString, string collectionName, string id);

        Task<MongoLogEntity> GetEntity(string connectionString, string collectionName, string id);

        Task<CmSupportEntity> GetProductEntity(string connectionString, string collectionName, string id);

        Task SaveEntity<T>(string connectionString, T mongoEntities);

        Task<IList<T>> GetEntities<T>(string connectionString);

        Task SaveExistingEntity<T>(string connectionString, UpdateDefinition<T> updateDefinition, string collectionName, string id);
        Task<T> GetEntityByPropertyAsync<T>(string connectionString, string collectionName, PropertyInfo propertyInfo, object value);
        Task<bool> DeleteEntityByPropertyAsync<T>(string connectionString, string collectionName, PropertyInfo propertyInfo, object value);
    }
}