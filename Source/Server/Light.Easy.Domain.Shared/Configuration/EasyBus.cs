namespace Light.Easy.Domain.Shared.Configuration
{
    public class EasyBus : ConfigWithConnection
    {
        public EBrokerType BrokerType { get; set; }

        public MessageData MessageData { get; set; }
    }
}
