namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System;

    public class MongoBase : IMongoBase
    {
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.String)]
        public string Id { get; set; }

        [BsonElement("_username")]
        [BsonRepresentation(BsonType.String)]
        public string Username { get; set; }

        [BsonElement("_timestamp")]
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime Timestamp { get; set; }

        [BsonElement("data")]
        public object Data { get; set; }

        public virtual void Apply<TSource, TTarget>(TSource source, TTarget target)
        {
            // dummy do nothing
        }

        public object GetId() => this.Id;
    }
}
