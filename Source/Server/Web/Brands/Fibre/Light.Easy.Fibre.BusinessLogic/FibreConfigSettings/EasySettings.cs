namespace Light.Easy.Fibre.BusinessLogic.FibreConfigSettings
{
    public class EasySettings
    {
        public string AppKey { get; set; }
        public bool UseBus { get; set; }
        public EasyLocalSettings Local { get; set; }
        public EasyGlobalSettings Global { get; set; }
    }

    public class EasyLocalSettings
    {
        public List<LocalInterface> Interfaces { get; set; }
    }

    public class LocalInterface
    {
        public string Id { get; set; }
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class EasyGlobalSettings
    {
        public BusSettings Bus { get; set; }
        public CacheSettings Cache { get; set; }
        public List<ContainerSettings> Containers { get; set; }
    }

    public class BusSettings
    {
        public string BrokerType { get; set; }
        public MessageDataSettings MessageData { get; set; }
        public RepositorySettings Repository { get; set; }
        public ConnectionSettings Connection { get; set; }
    }

    public class MessageDataSettings
    {
        public string Type { get; set; }
        public string ConString { get; set; }
        public string ContainerName { get; set; }
    }

    public class RepositorySettings
    {
        public string Type { get; set; }
        public string Url { get; set; }
    }

    public class ConnectionSettings
    {
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class CacheSettings
    {
        public ConnectionSettings Connection { get; set; }
    }

    public class ContainerSettings
    {
        public string Key { get; set; }
        public string Url { get; set; }
    }
}
