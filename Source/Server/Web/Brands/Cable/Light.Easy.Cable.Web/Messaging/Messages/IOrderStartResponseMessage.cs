namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using MassTransit;


    public interface IOrderStartResponseMessage
    {
        OrderStartResponseMessage[] Items { get; set; }
        string Error { get; }
    }

    public class OrderStartResponseMessage
    {
        public MessageData<byte[]> Pdf { get; set; }

        public string FileName { get; set; }
    }
}
