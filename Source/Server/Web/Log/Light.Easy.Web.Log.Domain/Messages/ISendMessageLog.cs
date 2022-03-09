namespace Light.Easy.Web.Log.Domain.Messages
{
    using System;

    public interface ISendMessageLog
    {
        SendMessageType MessageType { get; set; }

        string Subject { get; set; }

        string Body { get; set; }

        string Sender { get; set; }

        string Reciever { get; set; }

        DateTime SendOn { get; set; }
    }
}
