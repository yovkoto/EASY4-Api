namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.Extensions.Configuration;
    using MongoDB.Driver;
    using static Light.Easy.Domain.Common.Constants;

    public class MongoService : IMongoService
    {
        private string connectionString;

        public MongoService(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString(Constants.Connections.MongoDefault);
        }

        public MongoService(string connection)
        {
            this.connectionString = connection;
        }

        public async Task AddUpdateAsync<T>(T mongoEntity)
            where T : class, IHasId, IMongoBase, new()
        {
            try
            {
                var id = mongoEntity.GetId().ToString();

                var e = await this.GetByIdAsync<T>(id);

                if (e == null)
                {
                    await this.AddAsync(mongoEntity);
                }
                else
                {
                    var collection = await this.GetCollectionAsync<T>();

                    await collection.ReplaceOneAsync<T>(f => f.Id == mongoEntity.Id, mongoEntity);
                }
                //var collection = await this.GetCollectionAsync<T>();

                //var filter = Builders<T>.Filter.Eq(nameof(MongoBase.Id), (mongoEntity as IHasId).GetId());

                //await collection.ReplaceOneAsync<T>(f => f.GetId().ToString() == mongoEntity.GetId().ToString(), mongoEntity);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task AddUpdateAsync<T>(T mongoEntity, FilterDefinition<T> filter)
            where T : class, IHasId, IMongoBase, new()
        {
            try
            {
                var collection = await this.GetCollectionAsync<T>();
                await collection.ReplaceOneAsync(filter, mongoEntity, new ReplaceOptions { IsUpsert = true,  });
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task AddAsync<T>(T mongoEntity)
            where T : class, new()
        {
            try
            {
                var collection = await this.GetCollectionAsync<T>();
                await collection.InsertOneAsync(mongoEntity);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task UpdateAsync<T>(T mongoEntity)
            where T : class, IHasId, IMongoBase, new()
        {
            try
            {
                var collection = await this.GetCollectionAsync<T>();

                await collection.ReplaceOneAsync<T>(f => f.Id == mongoEntity.Id, mongoEntity);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task DeleteAsync<T>(string id)
            where T : class, IHasId, IMongoBase, new()
        {
            try
            {
                var collection = await this.GetCollectionAsync<T>();

                var filter = Builders<T>.Filter.Eq(nameof(MongoBase.Id), id);

                await collection.FindOneAndDeleteAsync<T>(filter);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task DropAsync<T>()
            where T : class, new()
        {
            MongoUrl url = new MongoUrl(this.connectionString);

            MongoClient client = new MongoClient(url);

            var mongoDb = client.GetDatabase(url.DatabaseName);

            var collectionName = typeof(T).Name;

            await mongoDb.DropCollectionAsync(collectionName);
        }

        public async Task<T> FindAsync<T>(string id)
            where T : class, IHasId, new()
        {
            try
            {
                var collection = await this.GetCollectionAsync<T>();

                var filter = Builders<T>.Filter.Eq(nameof(MongoBase.Id), id);

                return await collection.FindSync<T>(filter).FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<T> GetByIdAsync<T>(string id)
            where T : class, IMongoBase, new()
        {
            var collection = await this.GetCollectionAsync<T>();

            return collection
                .AsQueryable()
                .Where(x => x.Id == id)
                .FirstOrDefault();
        }

        public async Task<IEnumerable<T>> FilterIdAsync<T>(string needle)
            where T : class, IMongoBase, new()
        {
            var collection = await this.GetCollectionAsync<T>();

            return collection
                .AsQueryable()
                .Where(x => x.Id.Contains(needle))
                .ToList();
        }

        public async Task<TEntity> FindByIndexAsync<TEntity, TIndex>(string indexName, TIndex indexValue)
            where TEntity : class, new()
        {
            try
            {
                var collection = await this.GetCollectionAsync<TEntity>();

                var filter = Builders<TEntity>.Filter.Eq(indexName, indexValue);

                return await collection.FindSync<TEntity>(filter).FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<IList<T>> FilterAsync<T>(string field, string value)
            where T : class, new()
        {
            try
            {
                IMongoCollection<T> collection = await this.GetCollectionAsync<T>();

                var filter = Builders<T>.Filter.Eq(field, value);

                return await collection.Find(filter).ToListAsync();
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Mongo.ServerUnavailable, e);
            }
        }

        public async Task<IList<TM>> FilterLogAsync<T, TM>(string field, string value)
            where T : class, IMongoLogEntity, new()
            where TM : class, new()
        {
            try
            {
                var t = new T();

                IMongoCollection<TM> collection = await this.GetCollectionAsync<TM>(t.GetType().Name);

                var filter = Builders<TM>.Filter.Eq(field, value);

                return await collection.Find(filter).ToListAsync();
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Mongo.ServerUnavailable, e);
            }
        }

        public async Task<IList<T>> FilterAsync<T>(FilterDefinition<T> filter)
            where T : class, new()
        {
            try
            {
                IMongoCollection<T> collection = await this.GetCollectionAsync<T>();

                return await collection.Find(filter).ToListAsync();
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Mongo.ServerUnavailable, e);
            }
        }

        public async Task<IList<T>> ToListAsync<T>()
            where T : class, new()
            => await (await (await this.GetCollectionAsync<T>()).FindAsync(_ => true)).ToListAsync();

        public async Task<IList<T>> GetAsync<T>()
            where T : class, new()
        {
            List<T> data = new List<T>();

            try
            {
                IMongoCollection<T> collection = await this.GetCollectionAsync<T>();

                return await collection.Find(Builders<T>.Filter.Empty).ToListAsync();
            }
            catch (EasyException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new EasyException(ErrorCodes.Mongo.ServerUnavailable);
            }
        }

        public async Task<IMongoCollection<T>> GetCollectionAsync<T>()
            where T : class, new()
        {
            MongoUrl url = new MongoUrl(this.connectionString);

            MongoClient client = new MongoClient(url);

            var mongoDb = client.GetDatabase(url.DatabaseName);

            var collectionNames = (await mongoDb.ListCollectionNamesAsync()).ToList();

            var tableName = typeof(T).Name;

            if (!collectionNames.Contains(tableName))
            {
                await mongoDb.CreateCollectionAsync(tableName);

                await this.CreateIndexes<T>();
            }

            var collection = mongoDb.GetCollection<T>(typeof(T).Name);

            return collection;
        }

        public async Task<IMongoCollection<T>> GetCollectionAsync<T>(string tableName)
            where T : class, new()
        {
            MongoUrl url = new MongoUrl(this.connectionString);

            MongoClient client = new MongoClient(url);

            var mongoDb = client.GetDatabase(url.DatabaseName);

            var collectionNames = (await mongoDb.ListCollectionNamesAsync()).ToList();

            if (!collectionNames.Contains(tableName))
            {
                await mongoDb.CreateCollectionAsync(tableName);

                await this.CreateIndexes<T>();
            }

            var collection = mongoDb.GetCollection<T>(tableName);

            return collection;
        }

        public async Task Log(MongoLogEntityWrapper[] mongoEntities)
        {
            try
            {
                MongoUrl url = new MongoUrl(this.connectionString);

                var client = new MongoClient(url);

                var mongoDb = client.GetDatabase(url.DatabaseName);

                var collectionNames = (await mongoDb.ListCollectionNamesAsync()).ToList();

                foreach (var mongoEntity in mongoEntities)
                {
                    var entityName = mongoEntity.EntityName;

                    if (!collectionNames.Contains(entityName))
                    {
                        await mongoDb.CreateCollectionAsync(entityName);
                    }

                    var collection = mongoDb.GetCollection<MongoLogEntity>(entityName);

                    await collection.InsertOneAsync(mongoEntity.Entity);
                }
            }
            catch
            {
                return;
            }
        }

        public async Task CreateIndexesAuto()
        {
            var types = new HashSet<Type>();
            foreach (var assemblyName in Assembly.GetExecutingAssembly().GetReferencedAssemblies())
            {
                var assembly = Assembly.Load(assemblyName);
                foreach (var type in assembly.GetTypes().Where(t => t.FullName.StartsWith("Light.")))
                {
                    types.Add(type);
                }
            }

            foreach (var assemblyName in Assembly.GetEntryAssembly().GetReferencedAssemblies())
            {
                var assembly = Assembly.Load(assemblyName);
                foreach (var type in assembly.GetTypes().Where(t => t.FullName.StartsWith("Light.")))
                {
                    types.Add(type);
                }
            }

            foreach (var type in types)
            {
                if (this.ShouldCreateIndex(type))
                {
                    var methodRef = typeof(MongoService)
                        .GetMethod(nameof(this.CreateIndexes), BindingFlags.NonPublic | BindingFlags.Instance)
                        .MakeGenericMethod(type);

                    var result = (Task)methodRef.Invoke(this, null);
                    await result;
                }
            }
        }

        private async Task CreateIndexes<T>()
            where T : class, new()
        {
            if (this.ShouldCreateIndex(typeof(T)))
            {
                var x = new T() as IMongoIndexedCollection<T>;

                var idx = x.GetIndexes();

                var collection = await this.GetCollectionAsync<T>();

                foreach (var i in idx)
                {
                    await collection.Indexes.CreateOneAsync(i);
                }
            }
        }

        private bool ShouldCreateIndex(Type type)
        {
            return type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMongoIndexedCollection<>));
        }
    }
}
