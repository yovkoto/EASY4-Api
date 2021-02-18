namespace Light.Easy.Domain.Shared.Configuration
{
    using Light.Easy.Domain.Common;
    using System.Collections.Generic;
    using System.Linq;

    public class EasyConfiguration
    {
        public class GlobalContainerConfiguration {
            public List<EasyContainer> Containers { get; set; }

            public EasyBus Bus { get; set; }

            public EasyBus Redis { get; set; }
        }

        public static string Key => "Easy";

        public string AppKey { get; set; }

        public string JwtSecret { get; set; }

        public GlobalContainerConfiguration Global { get; set; }

        public EasyContainer Gateway
        {
            get
            {
                return this.Global.Containers.Where(x => x.Key == Constants.Containers.Gateway).First();
            }
        }

        public EasyContainer GetContainer(string key = null)
        {
            if (string.IsNullOrEmpty(key)) key = this.AppKey;

            return this.Global.Containers.Where(x => x.Key == key).FirstOrDefault();
        }
    }
}
