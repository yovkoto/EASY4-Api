namespace Light.Easy.Essentials.Epos.Domain.Web
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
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

    public class EposFileCache : ICacheable
    {
        private string id;

        public EposFileCache(string id)
        { 
            this.id = id;
        }

        public string ClientId { get; set; }

        /// <summary>
        /// represents the unique filekey for the cache e.g.: "epos:file#orderId".
        /// </summary>
        public string Key => $"{Constants.Containers.Epos}:file#{this.id}";
    }

    public enum EEposFileStatus
    { 
        Undefined = 0,
        Sent = 1,
        Failed = 2,
        Done = 4,
        Rejected = 8,
        InProcess = 16
    }

    public class EposFile : IMongoIndexedCollection<EposFile>, IAutoValidate, IHasCreator, IHasId
    {
        [BsonId]
        [BsonElement("_id")]
        [BsonRepresentation(BsonType.String)]
        public string Id { get; set; }

        [Required]
        public string Filename { get; set; }

        [Required]
        public string Content { get; set; }

        public string Creator { get; set; }

        public int Status { get; set; }

        public OperationReaction Callback { get; set; }

        // todo: (sm 2024-03-30) -> (dp) implement zip/unzip.
        [BsonIgnore]
        public bool Zipped { get; set; }

        [BsonIgnore]
        public string ContentEncoding { get; set; }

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
                new CreateIndexModel<EposFile>(new IndexKeysDefinitionBuilder<EposFile>().Ascending(x => x.Filename), new CreateIndexOptions() { }),
                new CreateIndexModel<EposFile>(new IndexKeysDefinitionBuilder<EposFile>().Ascending(x => x.Creator), new CreateIndexOptions() { }),
                new CreateIndexModel<EposFile>(new IndexKeysDefinitionBuilder<EposFile>().Ascending(x => x.EposClientId), new CreateIndexOptions() { }),
                new CreateIndexModel<EposFile>(new IndexKeysDefinitionBuilder<EposFile>().Ascending(x => x.Status), new CreateIndexOptions() { })
            };

            return res;
        }
    }

    public class EposFileProcessResponse
    { 
        public string FileId { get; set; }
    }
}
