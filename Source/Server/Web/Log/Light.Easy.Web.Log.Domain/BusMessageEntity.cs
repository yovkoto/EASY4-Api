namespace Light.Easy.Web.Log.Domain
{
    using Light.Easy.Domain.Data.Base;

    public class BusMessageEntity : BaseEntity<string>
    {
        public string Message { get; set; }
        public string QueueName { get; set; }
    }
}
