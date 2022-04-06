namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;
    using MassTransit.Topology;
    using System;

    [EntityName("epos-parser")]
    public interface IEposOutputMessage
    {
        bool IsPdf { get; set; }

        public string Requestor { get; set; }

        bool HasError { get; set; }

        string OrderId { get; set; }

        string FileName { get; set; }

        MessageData<byte[]> Xml { get; set; }

        DateTime OutputRecieved { get; set; }

        DateTime? InputCreated { get; set; }
    }
}
