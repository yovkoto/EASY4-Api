namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System;

    public class CmSupportEntity : IContainsError
    {
        [BsonId]
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("_brand")]
        [BsonRepresentation(BsonType.String)]
        public string Brand { get; set; }

        [BsonElement("_key")]
        [BsonRepresentation(BsonType.String)]
        public string Key { get; set; }

        [BsonElement("_osfKey")]
        [BsonRepresentation(BsonType.String)]
        public string OsfKey { get; set; }

        [BsonIgnore]
        public string HashKey => $"{this.Brand}-{this.Key}";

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
