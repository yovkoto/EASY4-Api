namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System.Collections.Generic;
    using MongoDB.Driver;


    public interface IMongoIndexedCollection<T>
    {
        IEnumerable<CreateIndexModel<T>> GetIndexes();
    }
}
