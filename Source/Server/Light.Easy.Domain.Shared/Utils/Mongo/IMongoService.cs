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

        Task AddAsync<T>(T mongoEntities);

        Task UpdateAsync<T>(T mongoEntities)
            where T : IHasId, IMongoBase;

        Task AddUpdateAsync<T>(T mongoEntities)
            where T : IHasId;

        Task DeleteAsync<T>(string id)
            where T : IHasId, IMongoBase;

        Task<IList<T>> GetAsync<T>();

        Task<IList<T>> FilterAsync<T>(string field, string value);

        Task<IList<T>> FilterAsync<T>(FilterDefinition<T> filter);

        Task<T> FindAsync<T>(string id)
            where T : IHasId;

        Task<IMongoCollection<T>> GetCollectionAsync<T>();
    }
}