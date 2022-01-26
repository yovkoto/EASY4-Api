namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using MassTransit;

    public interface ISendOrderDocumentsResponse : ICableBaseMessage
    {
        SendOrderDocumentsResponseItem[] Items { get; set; }
    }

    public class SendOrderDocumentsResponseItem
    {
        public MessageData<byte[]> Pdf { get; set; }

        public string FileName { get; set; }
    }
}
