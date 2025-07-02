namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System;

    public class MongoLogEntity : IContainsError, IHasId
    {
        [BsonId]
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("_key")]
        [BsonRepresentation(BsonType.String)]
        public string Key { get; set; }

        [BsonElement("_username")]
        [BsonRepresentation(BsonType.String)]
        public string Username { get; set; }

        [BsonElement("_type")]
        [BsonRepresentation(BsonType.String)]
        public string Type { get; set; }

        [BsonElement("_timestamp")]
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime Timestamp { get; set; }

        public string State { get; set; }

        public string EntityData { get; set; }

        [BsonIgnore]
        public EasyException Error { get; set; }

        [BsonIgnore]
        public object Context { get; set; }

        public void AppendError(EasyException error)
        {
            if (this is IContainsError)
            {
                this.Error = error;
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }

        public object GetId() => this.Id;
    }

    public interface IMongoLogEntity
    {
        string EntityData { get; set; }

        DateTime Timestamp { get; set; }
    }
}
