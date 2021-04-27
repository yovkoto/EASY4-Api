namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;
    using System;
    using System.IO;

    public interface IEposResponse
    {
        string OrderId { get; }

        MessageData<Stream> XmlStream { get; }
    }
}
