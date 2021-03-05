namespace Light.Easy.Domain.Messaging.Requests
{
    using System;
    using Light.Easy.Domain.Security;

    public interface IRequestBase
    {
        string RequestId { get; }

        Guid ListenerId { get; }

        OperationContext operation { get; set; }
    }

    public interface IResponseBase
    {
        string RequestId { get; }

        Guid ListenerId { get; }
    }
}
