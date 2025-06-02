namespace Light.Easy.Web.Otelo.BusinessLogic.ConfigSettings
{
    using System.Collections.Generic;

    public class EasySettings
    {
        public string Environment { get; set; }

        public string AppKey { get; set; }

        public GlobalSettings Global { get; set; }
    }

    public class GlobalSettings
    {
        public BusSettings Bus { get; set; }

        public CacheSettings Cache { get; set; }

        public List<ContainersSettings> Containers { get; set; }
    }

    public class BusSettings
    {
        public string BrokerType { get; set; }

        public RepositorySettings Repository { get; set; }
    }

    public class RepositorySettings
    {
        public string Type { get; set; }

        public string Url { get; set; }
    }

    public class CacheSettings
    {
        public ConnectionSettings Connection { get; set; }
    }

    public class ContainersSettings
    {
        public string Key { get; set; }

        public string Url { get; set; }
    }

    public class ConnectionSettings
    {
        public string Url { get; set; }
    }
}
