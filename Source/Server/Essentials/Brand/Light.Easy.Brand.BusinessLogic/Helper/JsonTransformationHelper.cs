namespace Light.Easy.Brand.BusinessLogic.Helper
{
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Provides helper methods for JSON processing, including deserialization and transformation.
    /// </summary>
    public static class JsonTransformationHelper
    {
        private static ILogger _logger;

        // Optional: Initialize logger externally (e.g., via dependency injection)
        public static void InitializeLogger(ILogger logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Wraps a JSON array inside an object with a "Data" property.
        /// If the input JSON is empty, it wraps an empty array into "Data".
        /// If the input is already an object, it is returned unchanged.
        /// </summary>
        public static string WrapArrayInObject(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                _logger?.LogWarning("Input JSON was null, empty, or whitespace. Wrapping an empty array inside an object.");

                var wrappedEmptyObject = new JObject
                {
                    ["Data"] = new JArray()
                };

                return wrappedEmptyObject.ToString(Formatting.None);
            }

            JToken token;
            try
            {
                token = JToken.Parse(json);
            }
            catch (JsonReaderException ex)
            {
                _logger?.LogError(ex.Message, $"Invalid JSON input. Wrapping an empty array inside an object.\nJson content: {json.ToString()}");

                var wrappedEmptyObject = new JObject
                {
                    ["Data"] = new JArray()
                };

                return wrappedEmptyObject.ToString(Formatting.None);
            }

            if (token.Type == JTokenType.Array)
            {
                var wrappedObject = new JObject
                {
                    ["Data"] = token
                };

                return wrappedObject.ToString(Formatting.None);
            }

            return token.ToString(Formatting.None); // Normalize formatting even if input was already an object
        }
    }
}
