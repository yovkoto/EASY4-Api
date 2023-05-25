namespace Light.Easy.Domain.Common.Utils.Mongo
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System;

    public class MongoLogEntity : IContainsError
    {

        [BsonId, BsonElement("_id"), BsonRepresentation(BsonType.ObjectId)]
        public String Id { get; set; }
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
    }
}
