namespace Light.Easy.Epos.Domain.Messaging
{
    using System;

    public interface IEposCheckMessage
    {
        Guid CorrelationId { get; set; }
    }
}
