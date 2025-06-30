namespace Light.Easy.Web.Log.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;

    public class SendMessageLogEntity : BaseEntity<long>
    {
        public SendMessageLogEntity()
        {
            this.SendOn = DateTime.Now;
        }

        public SendMessageType MessageType { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }

        public string Sender { get; set; }

        public string Reciever { get; set; }

        public DateTime SendOn { get; set; }
    }
}
