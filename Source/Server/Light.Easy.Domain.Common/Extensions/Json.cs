namespace Light.Easy.Domain.Common.Extensions
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;

    public class JsonHelper
    {
        public static JsonSerializerSettings Default
        {
            get
            {
                return new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    NullValueHandling = NullValueHandling.Ignore,
                    Formatting = Formatting.Indented,
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };
            }
        }

        public static JsonSerializerSettings RawIndented
        {
            get
            {
                return new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,

                    // NullValueHandling = NullValueHandling.Ignore,
                    Formatting = Formatting.Indented,
                    ContractResolver = new DefaultContractResolver()
                };
            }
        }

        public static JsonSerializerSettings Raw
        {
            get
            {
                return new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    ContractResolver = new DefaultContractResolver()
                };
            }
        }

        public static string Serialize(object data, JsonSerializerSettings settings)
        {
            return JsonConvert.SerializeObject(data, settings);
        }

        public static JsonSerializerSettings GetDefault()
        {
            return JsonHelper.Default;
        }
    }
}
