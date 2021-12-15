namespace Light.Easy.Epos.Domain.Messaging
{
    using System;

    public interface IEposStartRequestMessage<T> : IBigXmlMessage<T>
    {
        Guid CorrelationId { get; set; }

        // EposRequestSettings Settings { get; set; }
    }
}
