namespace Light.Easy.Domain.Security
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Error;
    using System;

    public enum EOperationResponse
    {
        /// <summary>
        /// result is being pushed to bus
        /// </summary>
        Bus = 0,
        /// <summary>
        /// A callback url has to be deliverd so the service cann push the response to it
        /// </summary>
        Callback = 1,
        /// <summary>
        /// Direct delivery 
        /// </summary>
        Deliver = 2
    }

    public class OperationContext
    {
        public Guid id { get; set; }

        public Guid? parentId { get; set; }

        public object model { get; set; }

        public ERequestType type { get; set; }

        public OperationData data { get; set; }

        public EasyPrincipal principal { get; set; }

        public OperationReaction reaction { get; set; }
    }

    public class OperationData
    {
        public string clientIp { get; set; }

        public string userAgent { get; set; }
    }

    public class OperationReaction
    {
        /// <summary>
        /// How should be the response delivered
        /// </summary>
        public EOperationResponse type { get; set; }

        public string url { get; set; }
    }

    public class OperationResponse
    { 
        public EasyException error { get; set; }
    }
}
