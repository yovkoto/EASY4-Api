namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;
    using System;
    using System.IO;

    public interface IEposRequestBasicMessage
    {
        // Guid CorrelationId { get; set; }

        public string FileName { get; set; }

        public string Requestor { get; set; }

        public MessageData<Stream> Xml { get; set; }

        DateTime InputCreated { get; set; }
    }

    public interface IEposRequestMessage : IEposRequestBasicMessage
    {
    }
}
