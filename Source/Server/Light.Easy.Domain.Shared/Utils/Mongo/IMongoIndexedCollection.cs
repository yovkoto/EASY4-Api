namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using MongoDB.Driver;
    using System.Collections.Generic;

    public interface IMongoIndexedCollection<T>
    {
        IEnumerable<CreateIndexModel<T>> GetIndexes();
    }
}
