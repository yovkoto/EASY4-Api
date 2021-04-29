namespace Light.Easy.Epos.Domain.Messaging
{
    using System;

    public interface IExpired
    {
        Guid CorrelationId { get; }

        Guid ExpirationTokenId { get; }
    }
}
