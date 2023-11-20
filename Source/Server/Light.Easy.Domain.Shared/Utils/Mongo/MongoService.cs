namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Microsoft.Extensions.Configuration;
    using MongoDB.Driver;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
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
            where T : class, IHasId, new()
        {
            try
            {
                var collection = await this.GetCollectionAsync<T>();

                var filter = Builders<T>.Filter.Eq(nameof(MongoBase.Id), (mongoEntity as IHasId).GetId());

                await collection.ReplaceOneAsync<T>(f => f.GetId().ToString() == mongoEntity.GetId().ToString(), mongoEntity);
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

                await this.CreateIndexes<T>(mongoDb);
            }

            var collection = mongoDb.GetCollection<T>(typeof(T).Name);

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
            MongoUrl url = new MongoUrl(this.connectionString);

            MongoClient client = new MongoClient(url);

            var mongoDb = client.GetDatabase(url.DatabaseName);

            var calling = Assembly.GetCallingAssembly().GetTypes();
            var cName = Assembly.GetCallingAssembly().GetName();

            var executing = Assembly.GetExecutingAssembly().GetTypes();
            var eName = Assembly.GetExecutingAssembly().GetName();

            var entry = Assembly.GetEntryAssembly().GetTypes();
            var exName = Assembly.GetEntryAssembly().GetName();

            int a = 5;
        }

        private async Task CreateIndexes<T>(IMongoDatabase db)
            where T : class, new()
        {
            if (typeof(T).GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMongoIndexedCollection<T>)))
            {
                var x = new T() as IMongoIndexedCollection<T>;

                var idx = x.GetIndexes();

                var collection = db.GetCollection<T>(typeof(T).Name);

                foreach (var i in idx)
                {
                    await collection.Indexes.CreateOneAsync(i);
                }
            }
        }
    }
}
