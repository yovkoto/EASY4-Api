namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Web.Messaging.Sagas;
    using MassTransit;
    using System.Collections.Generic;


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
