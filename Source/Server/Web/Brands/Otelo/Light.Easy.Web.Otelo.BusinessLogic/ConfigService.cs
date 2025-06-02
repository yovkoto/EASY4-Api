namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using MassTransit;
    using System.Collections.Generic;

    public class ConfigService
    {
        //public string ServiceName
        //{
        //    get
        //    {
        //        return "Otelo";
        //    }
        //}

        public string Environment { get; set; }

        //public ElasticsearchSettings Elasticsearch { get; set; }

        //public LoggingSettings Logging { get; set; }

        public string AppKey { get; set; }

        public GlobalSettings Global { get; set; }
    }

    public class GlobalSettings
    {
        public BusSettings Bus { get; set; }

        public CacheSettings Cache { get; set; }

        public ContainersSettings Containers { get; set; }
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

    //public class ElasticsearchSettings
    //{
    //    public string Uri { get; set; }

    //    public string Username { get; set; }
    //}

    //public class LoggingSettings
    //{
    //    public List<string> Enrich { get; set; }
    //}
}
