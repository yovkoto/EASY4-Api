namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;
    using System;
    using System.IO;

    public interface IEposStartRequest
    {
        string OrderId { get; }

        MessageData<Stream> XmlStream { get; }

        RequestSettings Settings { get; }
    }
}
