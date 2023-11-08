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
            where T : IHasId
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
            where T : IHasId, IMongoBase
        {
            try
            {
                var collection = await this.GetCollectionAsync<T>();

                //var filter = Builders<T>.Filter.Eq(nameof(MongoBase.Id), (mongoEntity as IHasId).GetId());

                await collection.ReplaceOneAsync<T>(f => f.Id == mongoEntity.Id, mongoEntity);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<T> FindAsync<T>(string id)
            where T : IHasId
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

        public async Task<EasyList<MongoLogEntity>> GetEntities(string entity, string id)
        {
            EasyList<MongoLogEntity> result = new EasyList<MongoLogEntity>();
            List<MongoLogEntity> data = new List<MongoLogEntity>();

            try
            {
                IMongoCollection<MongoLogEntity> collection = await this.GetCollectionAsync<MongoLogEntity>()
                    ?? throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");

                var filter = await collection.Find(Builders<MongoLogEntity>.Filter.Empty).ToListAsync();
                foreach (MongoLogEntity entityRecord in filter)
                {
                    JObject jsonObject = JObject.Parse(entityRecord.EntityData);

                    if (id == entityRecord.Key)
                    {
                        data.Add(entityRecord);
                    }

                    result.Data = data;
                }
            }
            catch (EasyException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new EasyException(ErrorCodes.Mongo.ServerUnavailable, "Server is unavailable");
            }

            return result;
        }

        public async Task<IList<T>> Get<T>()
        {
            List<T> data = new List<T>();

            try
            {
                IMongoCollection<T> collection = await this.GetCollectionAsync<T>()
                    ?? throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");

                return await collection.Find(Builders<T>.Filter.Empty).ToListAsync();
            }
            catch (EasyException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new EasyException(ErrorCodes.Mongo.ServerUnavailable, "Server is unavailable");
            }

            return null;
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

        public async Task<MongoLogEntity> GetEntity(string collectionName, string id)
        {
            MongoLogEntity result;

            try
            {
                var collection = await this.GetCollectionAsync<MongoLogEntity>();

                if (collection == null)
                {
                    throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");
                }

                var filter = Builders<MongoLogEntity>.Filter.Eq(e => e.Key, id);

                result = await (await collection.FindAsync(filter)).FirstOrDefaultAsync();
            }
            catch (EasyException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new EasyException(ErrorCodes.Mongo.ServerUnavailable, "Server is unavailable");
            }

            if (result == null)
            {
                throw new EasyException(ErrorCodes.Mongo.EntityNotFound, "Entity was not found");
            }

            return result;
        }

        public async Task<List<JObject>> GetOnlyModifiedRecordsFromMongo(string collectionName, bool fullObject)
        {
            var collection = await this.GetCollectionAsync<MongoLogEntity>();

            if (collection == null)
            {
                throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");
            }

            List<JObject> entityDataList = new List<JObject>();

            JObject previousRecord = null;
            JObject currentRecord = null;

            await Task.Run(() =>
            {
                foreach (MongoLogEntity entity in collection.FindSync(FilterDefinition<MongoLogEntity>.Empty).ToList())
                {
                    currentRecord = JObject.Parse(entity.EntityData);

                    if (previousRecord != null)
                    {
                        JObject result = this.CompareJObjectProperties(previousRecord, currentRecord, fullObject);

                        if (result != null)
                        {
                            entityDataList.Add(result);
                        }
                    }

                    previousRecord = currentRecord;
                }
            });

            return entityDataList;
        }

        public async Task<IMongoCollection<T>> GetCollectionAsync<T>()
        {
            MongoUrl url = new MongoUrl(this.connectionString);

            MongoClient client = new MongoClient(url);

            var mongoDb = client.GetDatabase(url.DatabaseName);

            var collectionNames = (await mongoDb.ListCollectionNamesAsync()).ToList();

            var tableName = typeof(T).Name;

            if (!collectionNames.Contains(tableName))
            {
                await mongoDb.CreateCollectionAsync(tableName);
            }

            var collection = mongoDb.GetCollection<T>(typeof(T).Name);

            return collection;
        }

        private JObject CompareJObjectProperties(JObject previousRecord, JObject currentRecord, bool fullObject)
        {
            JObject result = new JObject();
            foreach (var property in currentRecord.Properties())
            {
                var propertyName = property.Name;
                var oldValue = previousRecord.GetValue(propertyName);
                var newValue = property.Value;

                if (!JToken.DeepEquals(oldValue, newValue))
                {
                    result[propertyName] = oldValue;

                    if (previousRecord.ContainsKey("id") || previousRecord.ContainsKey("Id"))
                    {
                        result["id"] = previousRecord.GetValue("id");
                    }
                }
            }

            if (!result.HasValues)
            {
                result = null;
            }
            else if (fullObject)
            {
                result = previousRecord;
            }

            return result;
        }
    }
}
