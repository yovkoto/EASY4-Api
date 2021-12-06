namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using System;

    public interface IExpired
    {
        Guid CorrelationId { get; }

        Guid ExpirationTokenId { get; }
    }
}
