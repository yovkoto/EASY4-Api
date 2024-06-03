namespace Light.Easy.Essentials.Epos.Domain.Web
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Driver;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class EposFileCache : ICacheable
    {
        public string Id;

        public EposFileCache(string id)
        { 
            // for the file cache we need the original orderId without counter
            this.Id = EposFileCache.Normalize(id);
        }

        public string ClientId { get; set; }

        /// <summary>
        /// represents the unique filekey for the cache e.g.: "epos:file#orderId".
        /// </summary>
        public string Key => $"{Constants.Containers.Epos}:route#{this.Id}";

        public string GetOrderId() => EposFileCache.Normalize(this.Id.IndexOf('-') >= 0 ? this.Id.Split('-')[1] : this.Id);

        public static string Normalize(string data, bool order = true)
        {
            string input = data;

            if (!string.IsNullOrEmpty(input))
            {
                // remove file extension if any
                if (input.IndexOf(".") > 0)
                {
                    input = input.Substring(0, input.IndexOf("."));
                }

                // extract unique orderid
                if (input.IndexOf("_") > 0 && order)
                {
                    input = input.Substring(0, input.IndexOf("_"));
                }
            }

            return input;
        }

        public static string ForContainerNormalized(string container, string order) => order.StartsWith(container) ? $"{EposFileCache.Normalize(order)}" : $"{container}-{EposFileCache.Normalize(order)}";

        public static string ForContainer(string container, string order) => order.StartsWith(container) ? $"{EposFileCache.Normalize(order, false)}" : $"{container}-{EposFileCache.Normalize(order, false)}";
    }

    public enum EEposFileStatus
    { 
        Undefined = 0,
        Sent = 1,
        Failed = 2,
        Done = 4,
        Rejected = 8,
        InProcess = 16,
        Retry = 32
    }

    public class EposFile : MongoBase, IMongoIndexedCollection<EposFile>, IAutoValidate, IHasCreator, IHasId, IMongoBase
    {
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

        public IList<EposFile> Responses { get; set; }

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

        public void AddResponse(EposFile file)
        {
            if (this.Responses == null)
            { 
                this.Responses = new List<EposFile>();
            }

            this.Responses.Add(file);
        }
    }

    public class EposFileProcessResponse
    { 
        public string FileId { get; set; }
    }
}
