namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class FraudModel : MongoBase, IHasCreator
    {
        [Required]
        [BsonElement("_dateCreated")]
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime DateCreated { get; set; }

        [Required]
        [BsonElement("_vfLoginsCount")]
        [BsonRepresentation(BsonType.Int32)]
        public int VfLoginsCount { get; set; }

        [Required]
        [BsonElement("_oteloLoginsCount")]
        [BsonRepresentation(BsonType.Int32)]
        public int OteloLoginsCount { get; set; }

        [Required]
        [BsonElement("_dslLoginsCount")]
        [BsonRepresentation(BsonType.Int32)]
        public int DslLoginsCount { get; set; }

        [Required]
        [BsonElement("_isBlocked")]
        [BsonRepresentation(BsonType.Boolean)]
        public bool IsBlocked { get; set; }

        [Required]
        [BsonElement("_blockedIntil")]
        [BsonRepresentation(BsonType.DateTime)]
        [BsonDefaultValue(null)]
        public DateTime? Unitil { get; set; }

        [BsonElement("_creator")]
        [BsonRepresentation(BsonType.String)]
        /// <summary>
        /// Represents the username of the current delaer.
        /// </summary>
        public string Creator { get; set; }

        [Required]
        [BsonElement("_loggedInMsisdns")]
        public List<string> LoggedInMsisdns { get; set; }
    }
}
