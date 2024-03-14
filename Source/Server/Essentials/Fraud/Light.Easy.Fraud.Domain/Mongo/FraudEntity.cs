namespace Light.Easy.Fraud.Domain.Mongo
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Common.Vodafone;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System.ComponentModel.DataAnnotations;

    public class FraudEntity : IHasCreator
    {
        public static readonly string Separator = "-";

        private string id;

        [BsonId]
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.String)]
        public string Id
        {
            get
            {
                return this.id;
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

        [Required]
        [BsonElement("_void")]
        [BsonRepresentation(BsonType.String)]
        public string Void { get; set; }

        /// <summary>
        /// Represents the username of the customer being logged in.
        /// </summary>
        [Required]
        [BsonElement("_username")]
        [BsonRepresentation(BsonType.String)]
        public string Username { get; set; }

        [Required]
        [BsonElement("_brand")]
        [BsonRepresentation(BsonType.String)]
        public string Brand { get; set; }

        /// <summary>
        /// Will deliver uniqe mongo entity id e.g. void-vf-49123123.
        /// </summary>
        //public string Key
        //{
        //    get
        //    {
        //        return $"{VodafoneUsername.Clear(this.Creator)}{FraudEntity.Separator}{this.Brand}{FraudEntity.Separator}{MsisdnHelper.ToGermanMobile(this.Username)}";
        //    }
        //}

        public static readonly string BrandAll = "all";

        /// <summary>
        /// Will deliver uniqe mongo entity id e.g. void-vf-49123123.
        /// </summary>
        public string Key
        {
            get
            {
                return $"{Defaults.DummyVoid}{FraudEntity.Separator}{FraudEntity.BrandAll}{FraudEntity.Separator}{MsisdnHelper.ToGermanMobile(this.Username)}";
            }
        }
    }
}
