namespace Light.Easy.Domain.Messaging.Requests
{
    using Light.Easy.Domain.Security;
    using System;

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
