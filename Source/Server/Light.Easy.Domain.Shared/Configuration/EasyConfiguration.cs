namespace Light.Easy.Domain.Shared.Configuration
{
    using System.Collections.Generic;
    using System.Linq;

    public class EasyConfiguration
    {
        public static string Key => "Easy";

        public string AppKey { get; set; }

        public List<EasyContainer> Containers { get; set; }

        public EasyContainer Gateway
        {
            get
            {
                return this.Containers.Where(x => x.Key == Constants.Containers.Gateway).First();
            }
        }

        public EasyContainer GetContainer(string key = null)
        {
            if (string.IsNullOrEmpty(key)) key = this.AppKey;

            return this.Containers.Where(x => x.Key == key).FirstOrDefault();
        }
    }
}
