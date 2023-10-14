namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;

    public class EposCacheItem : ICacheable
    {
        public string TaskId { get; set; }

        /// <summary>
        /// Reference to the parent.
        /// </summary>
        public string ParentId { get; set; }

        public OperationContext Context { get; set; }

        /// <summary>
        /// The xml content as string.
        /// </summary>
        public string Content { get; set; }

        public string Key => $"{EposCache.Key}:item#{this.TaskId}";
    }
}
