namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System;

    public class CustomerLoginEntity
    {
        [BsonId]
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("_username")]
        [BsonRepresentation(BsonType.String)]
        public string Username { get; set; }

        [BsonElement("_vodafoneBlockTime")]
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime VodafoneBlockTime { get; set; }

        [BsonElement("_oteloBlockTime")]
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime OteloBlockTime { get; set; }

        [BsonElement("_dslBlockTime")]
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime DSLBlockTime { get; set; }

        [BsonElement("_loginCounterVf")]
        [BsonRepresentation(BsonType.Int32)]
        public int LoginCounterVf { get; set; }

        [BsonElement("_loginCounterDSL")]
        [BsonRepresentation(BsonType.Int32)]
        public int LoginCounterDSL { get; set; }

        [BsonElement("_loginCounterOtelo")]
        [BsonRepresentation(BsonType.Int32)]
        public int LoginCounterOtelo { get; set; }

        [BsonIgnore]
        public string CurrentBrand { get; set; }
    }
}
