namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;

    public class EposCacheItem : ICacheable
    {
        public class EposRequest
        {
            public EposRequest()
            {
            }

            public EposRequest(IEposModel data)
            {
                this.Request = data;

                this.Type = data.GetType().GetShortTypeName();
            }

            /// <summary>
            /// Assembly qualisiefd name of Request.
            /// </summary>
            public string Type { get; set; }

            public IEposModel Request { get; set; }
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

        /// <summary>
        /// The xml content as string.
        /// </summary>
        public string Response { get; set; }

        public string Key => $"{EposCache.Key}:item#{this.TaskId}";
    }
}
