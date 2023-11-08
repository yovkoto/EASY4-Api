namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using MongoDB.Driver;
    using Newtonsoft.Json.Linq;

    public interface IMongoService
    {
        Task Log(MongoLogEntityWrapper[] mongoEntities);

        Task<EasyList<MongoLogEntity>> GetEntities(string collectionName, string id);

        Task<MongoLogEntity> GetEntity(string collectionName, string id);

        Task AddAsync<T>(T mongoEntities);

        Task UpdateAsync<T>(T mongoEntities)
            where T : IHasId, IMongoBase;

        Task AddUpdateAsync<T>(T mongoEntities)
            where T : IHasId;

        Task<IList<T>> Get<T>();

        Task<T> FindAsync<T>(string id)
            where T : IHasId;

        Task<IMongoCollection<T>> GetCollectionAsync<T>();
    }
}