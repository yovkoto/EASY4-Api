namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using MongoDB.Driver;
    using MongoDB.Driver.Core.Configuration;
    using Newtonsoft.Json.Linq;
    using static Light.Easy.Domain.Common.Constants;

    public class MongoService : IMongoService
    {
        public async Task<MongoLogEntity> GetEntity(string connectionString, string collectionName, string id)
        {
            MongoLogEntity result;

            try
            {
                var collection = this.ConfigMongo<MongoLogEntity>(connectionString, collectionName);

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

        public async Task<CmSupportEntity> GetProductEntity(string connectionString, string collectionName, string id)
        {
            CmSupportEntity result;

            try
            {
                var collection = this.ConfigProductMongo(connectionString, collectionName);

                if (collection == null)
                {
                    throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");
                }

                var filter = Builders<CmSupportEntity>.Filter.Eq(e => e.Key, id);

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

        public async Task<List<JObject>> GetAccountPropertiesMongoByVoid(string connectionString, string collectionName, string voId, bool fullObject)
        {
            List<JObject> resultList = new List<JObject>();
            List<JObject> modifiedRecords = await this.GetOnlyModifiedRecordsFromMongo(connectionString, collectionName, fullObject);

            if (modifiedRecords != null)
            {
                foreach (var item in modifiedRecords)
                {
                    if (item.ContainsKey("id") && item["id"].ToString() == voId)
                    {
                        resultList.Add(item);
                    }
                }
            }

            return resultList;
        }

        public async Task<List<JObject>> GetOnlyModifiedRecordsFromMongo(string connectionString, string collectionName, bool fullObject)
        {
            var collection = this.ConfigMongo<MongoLogEntity>(connectionString, collectionName);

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

        public async Task<List<JObject>> GetAccountPropertiesLog<T>(string connectionString, string collectionName, string voId)
        {
            // v.g. 20230622 explanation why it was built like that:
            // from here we can not give reference to AccountPropertiesDTO so T was introduced and this type was given upon calling the method from the gateway
            // where this class is accesible, the deserialization is not done based on this type because we are losing the logic->
            // that we will save in mongo only modified columns for the certain object, so when we fetch it from mongo and when we cast it to
            // AccountProprtiesDTO we will also have everything that is inside of the class and then it will be hard to say which columns were changed by the user
            // with JObject we will return only the modified ones
            var collection = this.ConfigMongo<MongoLogEntity>(connectionString, collectionName);

            if (collection == null)
            {
                throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");
            }

            List<JObject> entityDataList = new List<JObject>();

            await Task.Run(() =>
            {
                foreach (MongoLogEntity entity in collection.FindSync(FilterDefinition<MongoLogEntity>.Empty).ToList())
                {
                    JObject jsonObject = JObject.Parse(entity.EntityData);

                    if (jsonObject.ContainsKey("id") && jsonObject["id"].ToString() == voId)
                    {
                        entityDataList.Add(jsonObject);
                    }
                }
            });

            return entityDataList;
        }

        private IMongoCollection<CmSupportEntity> ConfigProductMongo(string connectionString, string collectionName)
        {
            MongoUrl url = new MongoUrl(connectionString);
            MongoClient client = new MongoClient(url);
            var mongoDb = client.GetDatabase(url.DatabaseName);
            var collection = mongoDb.GetCollection<CmSupportEntity>(collectionName);
            return collection;
        }

        private IMongoCollection<T> ConfigMongo<T>(string connectionString, string collectionName)
        {
            MongoUrl url = new MongoUrl(connectionString);
            MongoClient client = new MongoClient(url);
            var mongoDb = client.GetDatabase(url.DatabaseName);
            var collection = mongoDb.GetCollection<T>(collectionName);
            return collection;
        }

        public async Task Log(string connectionString, MongoLogEntityWrapper[] mongoEntities)
        {
            try
            {
                MongoUrl url = new MongoUrl(connectionString);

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

        public async Task SaveEntity<T>(string connectionString, T mongoEntity)
        {
            try
            {
                MongoUrl url = new MongoUrl(connectionString);

                var client = new MongoClient(url);

                var mongoDb = client.GetDatabase(url.DatabaseName);

                var collectionNames = (await mongoDb.ListCollectionNamesAsync()).ToList();

                var tableName = typeof(T).Name;

                if (!collectionNames.Contains(tableName))
                {
                    await mongoDb.CreateCollectionAsync(tableName);
                }

                var collection = mongoDb.GetCollection<T>(tableName);

                await collection.InsertOneAsync(mongoEntity);
            }
            catch
            {
                return;
            }
        }

        public async Task<EasyList<MongoLogEntity>> GetEntities(string connectionString, string entity, string id)
        {
            EasyList<MongoLogEntity> result = new EasyList<MongoLogEntity>();
            List<MongoLogEntity> data = new List<MongoLogEntity>();

            try
            {
                IMongoCollection<MongoLogEntity> collection = this.ConfigMongo<MongoLogEntity>(connectionString, entity)
                    ?? throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");

                var filter = await collection.Find(Builders<MongoLogEntity>.Filter.Empty).ToListAsync();
                foreach (MongoLogEntity entityRecord in filter)
                {
                    JObject jsonObject = JObject.Parse(entityRecord.EntityData);
                    string entityRecordid = (string)jsonObject["id"];
                    string entityRecordId = (string)jsonObject["Id"];

                    if (entityRecordid == id || entityRecordId == id)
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

        public async Task<IList<T>> GetEntities<T>(string connectionString)
        {
            List<T> data = new List<T>();

            try
            {
                IMongoCollection<T> collection = this.ConfigMongo<T>(connectionString, typeof(T).Name)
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
    }
}
