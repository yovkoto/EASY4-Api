namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;
    using System;
    using System.IO;

    public interface IEposResponse
    {
        Guid CorrelationId { get; }

        MessageData<Stream> XmlStream { get; }
    }
}
