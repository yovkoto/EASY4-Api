namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;
    using System.IO;

    public interface IEposRequestMessage
    {
        // Guid CorrelationId { get; set; }

        public string FileName { get; set; }

        public MessageData<Stream> Xml { get; set; }
    }
}
