namespace Light.Easy.Cable.Web.Messaging
{
    using System;

    public interface IExpired
    {
        Guid CorrelationId { get; }

        Guid ExpirationTokenId { get; }
    }
}
