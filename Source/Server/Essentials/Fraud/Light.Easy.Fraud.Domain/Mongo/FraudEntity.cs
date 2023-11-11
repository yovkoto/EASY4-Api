namespace Light.Easy.Fraud.Domain.Mongo
{
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Common.Vodafone;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Driver;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class FraudEntity
    {
        public static readonly string Separator = "-";

        private string id;

        [BsonId]
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id
        {
            get
            {
                return this.Key;
            }
            set
            {
                this.id = value;
            }
        }

        [BsonElement("_creator")]
        [BsonRepresentation(BsonType.String)]
        /// <summary>
        /// Represents the username of the current delaer.
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// Represents the username of the customer being logged in.
        /// </summary>
        [BsonElement("_username")]
        [BsonRepresentation(BsonType.String)]
        public string Username { get; set; }

        [BsonElement("_brand")]
        [BsonRepresentation(BsonType.String)]
        public string Brand { get; set; }

        /// <summary>
        /// Will deliver uniqe mongo entity id e.g. void-vf-49123123.
        /// </summary>
        public string Key
        {
            get
            {
                return $"{VodafoneUsername.Clear(this.Creator)}{FraudEntity.Separator}{this.Brand}{FraudEntity.Separator}{MsisdnHelper.ToGermanMobile(this.Username)}";
            }
        }
    }
}
