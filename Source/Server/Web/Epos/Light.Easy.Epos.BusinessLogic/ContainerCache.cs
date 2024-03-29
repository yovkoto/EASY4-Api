namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class EposConfig : ICacheable
    {
        private readonly string key;

        public EposConfig(
            string key,
            ICache cache)
        {
            this.key = key;
        }

        public string Key => $"{ContainerContext.Current.Configuration.AppKey}";

        public EServiceStatus Status { get; set; }

        [JsonIgnore]
        public EposQueue Queue { get; set; }
    }

    public class EposContext
    {
        private readonly EposConfig config;

        private readonly ICache cache;

        public EposContext(ICache cache)
        {
            this.cache = cache;
        }

        private void Init()
        { 
            
        }
    }
}
