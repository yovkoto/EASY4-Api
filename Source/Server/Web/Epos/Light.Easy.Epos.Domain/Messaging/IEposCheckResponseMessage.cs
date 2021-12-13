namespace Light.Easy.Epos.Domain.Messaging
{
    using System;

    public interface IEposCheckResponseMessage
    {
        Guid CorrelationId { get; set; }
    }
}
