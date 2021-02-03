namespace Light.Easy.Domain.Messaging.Requests
{
    using System;

    public interface PortfolioRequest : RequestBase
    {
        Guid ListenerId { get; }
    }
}
