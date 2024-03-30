namespace Light.Easy.Essentials.Epos.Domain.Web
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Driver;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Text;
    using System.Xml.Linq;

    public class EposFile : IMongoIndexedCollection<EposFile>, IAutoValidate, IHasCreator, IHasId
    {
        [BsonId]
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.String)]
        public string Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public string Creator { get; set; }

        public string Username { get; set; }

        public OperationReaction Callback { get; set; }

        // todo: (sm 2024-03-30) -> (dp) implement zip/unzip.
        [BsonIgnore]
        public bool Zipped { get; set; }

        [BsonIgnore]
        public string ContentEncoding { get; set; } = Constants.ContentEncoding.Base64;

        /// <summary>
        /// will contain the original orderId of an xml.
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// Will mark a file being processed in the old/current logic.
        /// </summary>
        public bool IsLegacy { get; set; } = true;

        /// <summary>
        /// the one which has served the file to remote epos.
        /// </summary>
        public string EposClientId { get; set; }

        public object GetId() => this.Id;

        /// <summary>
        /// indexes for faster search. <see cref="IMongoIndexedCollection"/> how to apply/modify.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<CreateIndexModel<EposFile>> GetIndexes()
        {
            var res = new List<CreateIndexModel<EposFile>>
            {
                new CreateIndexModel<EposFile>(new IndexKeysDefinitionBuilder<EposFile>().Ascending(x => x.Name), new CreateIndexOptions() { }),
                new CreateIndexModel<EposFile>(new IndexKeysDefinitionBuilder<EposFile>().Ascending(x => x.Username), new CreateIndexOptions() { }),
                new CreateIndexModel<EposFile>(new IndexKeysDefinitionBuilder<EposFile>().Ascending(x => x.EposClientId), new CreateIndexOptions() { }),
            };

            return res;
        }
    }
}
