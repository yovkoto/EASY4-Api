namespace Light.Easy.Domain.Common.Configuration
{
    public class EasyBus : ConfigWithConnection
    {
        public EBrokerType BrokerType { get; set; }

        public MessageData MessageData { get; set; }

        public BusRepository Repository { get; set; }
    }

    public enum EBrokerType
    {
        NotConfigurated,
        Rabbit,
        AzureServiceBus
    }

}
