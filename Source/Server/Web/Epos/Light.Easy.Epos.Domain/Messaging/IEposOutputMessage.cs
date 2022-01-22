namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;
    using MassTransit.Topology;

    [EntityName("epos-parser")]
    public interface IEposOutputMessage
    {
        bool IsPdf { get; set; }

        bool HasError { get; set; }

        string OrderId { get; set; }

        string FileName { get; set; }

        MessageData<byte[]> Xml { get; set; }
    }
}
