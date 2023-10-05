namespace Light.Easy.Domain.Common.Utils
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Extensions;
    using Newtonsoft.Json;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Interfaces;

    public class JsonObject
    {
        public object Data { get; set; }

        public string Type { get; set; }

        /// <summary>
        /// Creates a new <see cref="JsonObject"/> with the given type and data.
        /// </summary>
        /// <param name="model">The model to be wrapped and serialized.</param>
        /// <param name="jsonSettings">Optional JsonHelper settings.</param>
        /// <returns>String containing the type and the data of the object serailized as json.</returns>
        public static string ToString(object model, JsonSerializerSettings jsonSettings = null) => JsonHelper.Serialize(
            new JsonObject()
        {
            Type = model.GetType().GetShortTypeName(),
            Data = model
        }, jsonSettings ?? JsonHelper.Default);

        public static T Parse<T>(string data) => JsonHelper.Deserialize<T>(data);

        public static object Parse(string data)
        {
            var o = JsonConvert.DeserializeObject<JsonObject>(data);

            if (!string.IsNullOrEmpty(o.Type))
            {
                var t = System.Type.GetType(o.Type);

                return JsonConvert.DeserializeObject(JsonConvert.SerializeObject(o.Data), t);
            }

            return null;
        }
    }

    public class JsonLogAttribute : Attribute { }

    public interface IJsonLog : IHasProperties
    {
    }
}
