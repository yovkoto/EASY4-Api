namespace Light.Easy.Web.Log.Domain
{
    using Light.Easy.Domain.Data.Base;

    public class BusMessageEntity : BaseEntity<string>
    {
        public string QueueName { get; set; }

        public string Message { get; set; }

        public EBusQueueType QueueType { get; set; }
    }
}
