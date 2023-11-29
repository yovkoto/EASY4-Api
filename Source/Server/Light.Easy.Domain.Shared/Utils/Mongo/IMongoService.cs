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

        Task AddAsync<T>(T mongoEntities)
            where T : class, new();

        Task UpdateAsync<T>(T mongoEntities)
            where T : class, IHasId, IMongoBase, new();

        Task AddUpdateAsync<T>(T mongoEntities)
            where T : class, IHasId, new();

        Task DeleteAsync<T>(string id)
            where T : class, IHasId, IMongoBase, new();

        Task<IList<T>> GetAsync<T>()
            where T : class, new();

        Task<IList<T>> FilterAsync<T>(string field, string value)
            where T : class, new();

        Task<IList<T>> FilterAsync<T>(FilterDefinition<T> filter)
            where T : class, new();

        Task<T> FindAsync<T>(string id)
            where T : class, IHasId, new();

        Task<IMongoCollection<T>> GetCollectionAsync<T>()
            where T : class, new();

        Task CreateIndexesAuto();
    }
}