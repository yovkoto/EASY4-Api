namespace Light.Easy.Epos.Domain.Messaging
{
    using MassTransit;

    public interface IBigXmlMessage<T>
    {
        public MessageData<T> Xml { get; set; }
    }
}
