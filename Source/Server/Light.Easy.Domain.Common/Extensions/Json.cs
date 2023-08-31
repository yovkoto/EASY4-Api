namespace Light.Easy.Domain.Common.Extensions
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using System.Reflection;
    using System.Linq;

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
                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                };
            }
        }

        public static JsonSerializerSettings DefaultPreserveJsonProps
        {
            get
            {
                return new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    NullValueHandling = NullValueHandling.Ignore,
                    Formatting = Formatting.Indented,
                    ContractResolver = new EasyCamelCaseResolver()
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
                    ContractResolver = new DefaultContractResolver(),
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
                    ContractResolver = new DefaultContractResolver(),
                };
            }
        }

        public static string Serialize(object data, JsonSerializerSettings settings) => JsonConvert.SerializeObject(data, settings);

        public static JsonSerializerSettings GetDefault() => Default;
    }

    /// <summary>
    /// added to preserve jsonproperty.
    /// </summary>
    public class EasyCamelCaseResolver : CamelCasePropertyNamesContractResolver
    {
        protected override JsonProperty CreateProperty(MemberInfo member,
            MemberSerialization memberSerialization)
        {
            try
            {
                var res = base.CreateProperty(member, memberSerialization);

                var attrs = member
                    .GetCustomAttributes(typeof(JsonPropertyAttribute), true);

                if (attrs.Any())
                {
                    var attr = (attrs[0] as JsonPropertyAttribute);
                    if (res.PropertyName != null)
                        res.PropertyName = attr.PropertyName;
                }

                return res;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex);

                throw ex;
            }
        }
    }
}
