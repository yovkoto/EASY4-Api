namespace Light.Easy.Web.Log.Domain.Messages
{
    public class ForwardedBusMessage
    {
        public string Id { get; set; }

        public string QueueName { get; set; }

        public string ForwardedMessage { get; set; }

        public string QueueType { get; set; }
    }
}
