namespace Light.Easy.Domain.Common.Extensions
{
    using System;
    using System.Linq;
    using System.Reflection;
    using Light.Easy.Domain.Common.Utils.ValueProviders;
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
                    ContractResolver = new OurContractResolver(),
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

        public static JsonSerializerSettings LogReduced
        {
            get
            {
                return new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    NullValueHandling = NullValueHandling.Ignore,
                    Formatting = Formatting.Indented,
                    ContractResolver = new LogReducedResolver()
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
                    Formatting = Formatting.None,
                    ContractResolver = new DefaultContractResolver(),
                };
            }
        }

        public static string Serialize(object data, JsonSerializerSettings settings) => JsonConvert.SerializeObject(data, settings);

        public static T Deserialize<T>(string data) => JsonConvert.DeserializeObject<T>(data);

        public static bool TryDeserialize<T>(string data, out T target)
        {
            target = default;

            try
            {
                target = JsonConvert.DeserializeObject<T>(data);

                return true;
            }
            catch (System.Exception)
            {
                return false;
            }
        }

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

    public class LogReducedResolver : CamelCasePropertyNamesContractResolver
    {
        public LogReducedResolver()
            : base()
        {
            this.NamingStrategy = new OurNamingStrategy();
        }

        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            var prop = base.CreateProperty(member, memberSerialization);
            prop.ValueProvider = new LengthRestrictionValueProvider(prop.ValueProvider, prop.PropertyName);
            return prop;
        }
    }

    public class OurContractResolver : CamelCasePropertyNamesContractResolver
    {
        public OurContractResolver()
            : base()
        {
            this.NamingStrategy = new OurNamingStrategy();
        }

        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            var prop = base.CreateProperty(member, memberSerialization);

            return prop;
        }
    }

    public class OurNamingStrategy : CamelCaseNamingStrategy
    {
        protected override string ResolvePropertyName(string propertyName)
        {
            // if (propertyName.Equals("ID"))
            //    return "id";

            // return the camelCase
            propertyName = base.ResolvePropertyName(propertyName);

            // if (propertyName.EndsWith("ID"))
            //    propertyName = propertyName.Substring(0, propertyName.Length - 1) + "d";
            return propertyName;
        }
    }

    public static class JsonExtensions
    {
        public static T JsonClone<T>(this T obj)
        {
            string data = JsonConvert.SerializeObject(obj);

            return JsonConvert.DeserializeObject<T>(data);
        }

        public static T JsonClone<T>(this T obj, Action<T> apply)
        {
            var o = obj.JsonClone<T>();

            apply?.Invoke(o);

            return o;
        }

        public static TTarget JsonCast<TSource, TTarget>(this TSource obj) => JsonConvert.DeserializeObject<TTarget>(JsonConvert.SerializeObject(obj));

        public static TTarget JsonCast<TSource, TTarget>(this TSource obj, Action<TTarget> apply)
        {
            var o = JsonConvert.DeserializeObject<TTarget>(JsonConvert.SerializeObject(obj));

            apply?.Invoke(o);

            return o;
        }
    }
}
