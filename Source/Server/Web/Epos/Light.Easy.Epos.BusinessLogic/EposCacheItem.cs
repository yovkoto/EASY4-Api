namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.IO;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using static Light.Easy.Domain.Common.Constants;

    public class EposCacheItem : ICacheable
    {
        public class EposRequest
        {
            private IEposModel model;

            public EposRequest()
            {
            }

            public EposRequest(IEposModel model)
            {
                this.Model = model;

                this.Type = model.GetType().GetShortTypeName();
            }

            /// <summary>
            /// Assembly qualisiefd name of Request.
            /// </summary>
            public string Type { get; set; }

            public IEposModel Model
            {
                get
                {
                    return this.model;
                }

                set
                {
                    this.model = value;

                    // prevent masstransit overwriting the value.
                    if (this.Type == null)
                    {
                        this.Type = this.model.GetType().GetShortTypeName();
                    }
                }
            }

            public object Unwrap()
            {
                if (string.IsNullOrEmpty(this.Type))
                {
                    throw new EasyException(ErrorCodes.Container.Epos.EposModelTypeNotConfigured);
                }

                return this.Model.ToInstance(this.Type);
            }

            public Stream GetStream()
            {
                return this.Unwrap().XmlToStream();
            }
        }

        /// <summary>
        /// Represents the unique epos AuftragsId.
        /// </summary>
        public string TaskId { get; set; }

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

    public class EposRequest : EposCacheItem
    {
    }

    public class EposResponse : EposCacheItem
    {
    }
}
