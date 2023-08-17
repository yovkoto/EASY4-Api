namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using System;

    public interface IExpired : ICableBaseMessage
    {
        // Guid CorrelationId { get; }
        Guid ExpirationTokenId { get; }
    }
}
