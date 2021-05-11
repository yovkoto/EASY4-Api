using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Common.Extensions
{
    public class JsonHelper
    {
        public static JsonSerializerSettings Default {
            get {
                return new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    NullValueHandling = NullValueHandling.Ignore,
                    Formatting = Formatting.Indented,
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };
            }
        }

        public static JsonSerializerSettings GetDefault() {
            return JsonHelper.Default;
        }
    }
}
