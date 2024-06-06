namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Interfaces;
    using MongoDB.Driver;

    public interface IMongoService
    {
        Task Log(MongoLogEntityWrapper[] mongoEntities);

        Task AddAsync<T>(T mongoEntities)
            where T : class, new();

        Task UpdateAsync<T>(T mongoEntities)
            where T : class, IHasId, IMongoBase, new();

        Task AddUpdateAsync<T>(T mongoEntities)
            where T : class, IHasId, IMongoBase, new();

        Task AddUpdateAsync<T>(T mongoEntity, FilterDefinition<T> filter)
            where T : class, IHasId, IMongoBase, new();

        Task DeleteAsync<T>(string id)
            where T : class, IHasId, IMongoBase, new();

        Task DropAsync<T>()
            where T : class, new();

        Task<IList<T>> GetAsync<T>(FilterDefinition<T> filter)
            where T : class, new();

        Task<T> GetByIdAsync<T>(string id)
            where T : class, IMongoBase, new();

        Task<IList<T>> FilterAsync<T>(string field, string value)
            where T : class, new();

        Task<IList<TM>> FilterLogAsync<T, TM>(string field, string value)
            where T : class, IMongoLogEntity, new()
            where TM : class, new();

        Task<IEnumerable<T>> FilterIdAsync<T>(string needle)
            where T : class, IMongoBase, new();

        Task<IList<T>> FilterAsync<T>(FilterDefinition<T> filter)
            where T : class, new();

        Task<T> FindAsync<T>(string id)
            where T : class, IHasId, new();

        Task<TEntity> FindByIndexAsync<TEntity, TIndex>(string indexName, TIndex indexValue)
            where TEntity : class, new();

        Task<IMongoCollection<T>> GetCollectionAsync<T>()
            where T : class, new();

        Task<IMongoCollection<T>> GetCollectionAsync<T>(string tableName)
            where T : class, new();

        Task<IList<T>> ToListAsync<T>()
            where T : class, new();
        Task CreateIndexesAuto();
    }
}