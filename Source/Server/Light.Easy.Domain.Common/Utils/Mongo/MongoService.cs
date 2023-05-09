namespace Light.Easy.Domain.Common.Utils.Mongo
{
    using Light.Easy.Domain.Shared.Error;
    using MongoDB.Driver;
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class MongoService : IMongoService
    {
        public async Task<MongoLogEntity> GetEntity(string connectionString, string collectionName, string id)
        {
            MongoLogEntity result;

            try
            {
                MongoUrl url = new MongoUrl(connectionString);

                var client = new MongoClient(url);

                var mongoDb = client.GetDatabase(url.DatabaseName);

                var collection = mongoDb.GetCollection<MongoLogEntity>(collectionName);

                if (collection == null)
                {
                    throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");
                }

                var filter = Builders<MongoLogEntity>.Filter.Eq(e => e.Id, id);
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
    }
}
