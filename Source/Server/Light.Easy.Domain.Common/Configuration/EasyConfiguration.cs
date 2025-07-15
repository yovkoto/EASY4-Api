namespace Light.Easy.Domain.Common.Configuration
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Models;

    public class EasyConfiguration
    {
        public class ContainerConfiguration
        {
            public List<EasyContainer> Containers { get; set; }

            public EasyBus Bus { get; set; }

            public EasyCacheConfiguration Cache { get; set; }

            public TransactionManagerConfiguration TransactionManager { get; set; }

            public SrgConfiguration SRG { get; set; }

            public bool HasOwnExceptionHandling { get; set; }

            public List<EasyConnection> Interfaces { get; set; }
        }

        public static string Key => "Easy";

        public EMode Mode { get; set; }

        public string AppKey { get; set; }

        public EVAinfo EVAinfo { get; set; }

        public string JwtSecret { get; set; }

        public bool UseMockups { get; set; }

        public bool UseBus { get; set; }

        public bool Initialized { get; set; }

        public List<APIsSettings> Api { get; set; }

        public ContainerSecurtity Security { get; set; }

        public ContainerFraud Fraud { get; set; }

        public ContainerMessaging Messaging { get; set; }

        public ContainerUsers Users { get; set; }

        public ContainerConfiguration Global { get; set; }

        public ContainerConfiguration Local { get; set; }

        public Dictionary<string, string> Properties { get; set; }

        public EasyContainer Gateway => this.Global.Containers?.FirstOrDefault(x => x.Key == Constants.Containers.Gateway);

        public EasyContainer GetContainer(string key = null)
        {
            if (string.IsNullOrEmpty(key))
            {
                key = this.AppKey;
            }

            return this.Global.Containers.Where(x => x.Key == key).FirstOrDefault();
        }

        public string GetProperty(string key)
        {
            if (this.Properties != null)
            {
                var kvp = this.Properties.FirstOrDefault(x => x.Key == key);

                return kvp.Value;
            }

            return null;
        }
    }

    public class EVAinfo
    {
        public string Token { get; set; }
    }

    public enum EMode
    {
        undefined = 0,
        dev = 1,
        prod = 2,
        staging = 4,
        light = 8
    }
}
