namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using System;

    public interface ICableBaseMessage
    {
        Guid CorrelationId { get; }
    }
}
