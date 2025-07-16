namespace Light.Easy.Web.IO.Domain.Config
{
    public enum ESmsServerType
    {
        VfSmsc,
        AwsSNS
    }

    public class SmppSettings
    {
        public string Sender { get; set; }

        public string SystemId { get; private set; }

        public string Password { get; private set; }

        public string Gateway { get; private set; }

        public int Port { get; private set; }

        public bool AllowReceive { get; private set; }

        public bool AllowTransmit { get; private set; }

        public string SystemType { get; private set; }

        public int EnquireLinkFrequency { get; private set; }

        public int ApplicationInactivityTimeout { get; private set; }

        public int ApplicationResponseTimeout { get; private set; }

        public int AutoReconnectDelay { get; private set; }

        public int KeepAliveInterval { get; private set; }

        public int ReconnectInteval { get; private set; }

        public ESmsServerType ServerType { get; private set; }
    }
}
