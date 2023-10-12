namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using System.Threading.Tasks;

    public class EposCache
    {
        public static readonly string Key = "epos";

        private readonly ICache cache;

        public EposCache(ICache cache)
        {
            this.cache = cache;
        }

        public class EposCacheItem : ICacheable
        {
            public string TaskId { get; set; }

            /// <summary>
            /// Reference to the parent.
            /// </summary>
            public string ParentId { get; set; }

            public OperationContext Context { get; set; }

            public string Key => $"{EposCache.Key}:item#{this.TaskId}";
        }

        public async Task<EposCacheItem> Find(string taskId) => await this.cache.GetObjectAsync<EposCacheItem>(taskId);
    }
}
