namespace Light.Easy.EposParser.Web.Messaging.Messages
{
    using MassTransit;
    using System;

    public interface IEposOutputMessage
    {
        bool IsPdf { get; set; }

        string Requestor { get; set; }

        bool HasError { get; set; }

        string OrderId { get; set; }

        string FileName { get; set; }

        MessageData<byte[]> Xml { get; set; }

        DateTime OutputRecieved { get; set; }

        DateTime? InputCreated { get; set; }
    }
}
