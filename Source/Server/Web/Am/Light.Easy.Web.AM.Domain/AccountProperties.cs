namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class AccountProperties : AccountPropertiesDTO, ILogHistory, IMongoLogEntity
    {
        public virtual Account Account { get; set; }

        [NotMapped]
        public string EntityData { get; set; }

        [NotMapped]
        public DateTime Timestamp { get; set; }
    }

    public class AccountPropertiesX
    {
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("_username")]
        [BsonRepresentation(BsonType.String)]
        public string Username { get; set; }

        [BsonElement("_type")]
        [BsonRepresentation(BsonType.String)]
        public string Type { get; set; }

        [BsonElement("_timestamp")]
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime Timestamp { get; set; }

        [BsonElement("_key")]
        [BsonRepresentation(BsonType.String)]
        public string Key { get; set; }

        public string EntityData { get; set; }

        public string State { get; set; }
    }
}
