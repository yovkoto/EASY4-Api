namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;
    using MassTransit.Topology;
    using System.IO;

    [EntityName("epos-parser")]
    public interface IEposOutputMessage
    {
        bool IsPdf { get; set; }

        bool HasError { get; set; }

        string OrderId { get; set; }

        string FileName { get; set; }

        MessageData<Stream> Xml { get; set; }
    }
}
