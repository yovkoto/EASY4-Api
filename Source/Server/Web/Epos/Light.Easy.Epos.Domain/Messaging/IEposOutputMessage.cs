namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;
    using System.IO;

    public interface IEposOutputMessage
    {
        bool IsPdf { get; set; }

        bool HasError { get; set; }

        string OrderId { get; set; }

        string FileName { get; set; }

        public MessageData<Stream> Xml { get; set; }
    }
}
