namespace Light.Easy.Domain.Shared.Utils
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public static class MaskData
    {
        public static void MaskSensitiveData(JToken token)
        {
            if (token is JObject obj)
            {
                foreach (JProperty property in obj.Properties())
                {
                    if (property.Name.ToLower() == "password")
                    {
                        property.Value = "****";
                    }
                    else
                    {
                        MaskSensitiveData(property.Value);
                    }
                }
            }
            else if (token is JArray array)
            {
                foreach (JToken item in array)
                {
                    MaskSensitiveData(item);
                }
            }
            else if (token is JValue value && value.Type == JTokenType.String)
            {
                // If the token is a string, parse it to an object
                // and check if there is a password to mask
                try
                {
                    JObject parsedObj = JObject.Parse(value.Value.ToString());
                    MaskSensitiveData(parsedObj);
                    value.Value = parsedObj.ToString(Formatting.None);
                }
                catch (JsonException)
                {
                }
            }
        }
    }
}
