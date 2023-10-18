namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;

    public class EposCacheItem : ICacheable
    {
        public class EposRequest
        {
            public Type Type { get; set; }

            public object Request { get; set; }
        }

        /// <summary>
        /// Represents the unique epos AuftragsId.
        /// </summary>
        public Guid TaskId { get; set; }

        /// <summary>
        /// Represents the OC which caused this item.
        /// </summary>
        public Guid OperationId { get; set; }

        public EposRequest Request { get; set; }

        public string Response { get; set; }

        /// <summary>
        /// The xml content as string.
        /// </summary>
        public string Content { get; set; }

        public string Key => $"{EposCache.Key}:item#{this.TaskId}";
    }
}
