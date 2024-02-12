namespace Light.Easy.Epos.Domain.Messaging
{
    using System;
    using System.IO;
    using MassTransit;

    public interface IEposRequestBasicMessage
    {
        // Guid CorrelationId { get; set; }
        public string FileName { get; set; }

        public string Requestor { get; set; }

        public MessageData<Stream> Xml { get; set; }

        public DateTime InputCreated { get; set; }
    }

    public interface IEposRequestMessage : IEposRequestBasicMessage
    {
    }
}
