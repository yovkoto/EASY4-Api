namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using MassTransit;
    using System;

    public interface ISendOrderDocumentsResponse
    {
        Guid CorrelationId { get; set; }

        SendOrderDocumentsResponseItem[] Items { get; set; }
    }

    public class SendOrderDocumentsResponseItem
    {
        public MessageData<byte[]> Pdf { get; set; }

        public string FileName { get; set; }
    }
}
