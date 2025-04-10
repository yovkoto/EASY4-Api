namespace Light.Easy.Brand.BusinessLogic.Helper
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Provides helper methods for JSON processing, including deserialization and transformation.
    /// </summary>
    public static class JsonTransformationHelper
    {
        /// <summary>
        /// Wraps a JSON array inside an object with a "Data" property.
        /// If the input JSON is already an object, it is returned unchanged.
        /// </summary>
        public static string WrapArrayInObject<T>(string json)
        {
            var token = JToken.Parse(json);

            if (token.Type == JTokenType.Array)
            {
                var wrappedObject = new JObject
                {
                    ["Data"] = token // Wrap the array inside "Data"
                };

                return wrappedObject.ToString(Formatting.None); // Return formatted JSON
            }

            return json; // If it's not an array, return it as is
        }
    }
}
