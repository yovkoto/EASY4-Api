namespace Light.Easy.Fraud.Domain.Mongo
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Driver;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class FraudEntity
    {
        [BsonId]
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("_creator")]
        [BsonRepresentation(BsonType.String)]
        /// <summary>
        /// Represents the username of the current delaer.
        /// </summary>
        public string Creator { get; set; }

        [BsonElement("_username")]
        [BsonRepresentation(BsonType.String)]
        public string Username { get; set; }

        [BsonElement("_brand")]
        [BsonRepresentation(BsonType.String)]
        public string Brand { get; set; }

        public IEnumerable<CreateIndexModel<FraudEntity>> CreateIndexes()
        {
            var res = new List<CreateIndexModel<FraudEntity>>();

            res.Add(new CreateIndexModel<FraudEntity>(
                 new IndexKeysDefinitionBuilder<FraudEntity>()
                    .Ascending(x => x.Creator),
                 new CreateIndexOptions() { }));


            res.Add(new CreateIndexModel<FraudEntity>(
                 new IndexKeysDefinitionBuilder<FraudEntity>()
                    .Ascending(x => x.Creator)
                    .Ascending(x => x.Username)
                    .Ascending(x => x.Brand),
                 new CreateIndexOptions() { }));

            return res;
        }
    }
}
