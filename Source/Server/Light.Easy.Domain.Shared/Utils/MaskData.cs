namespace Light.Easy.Domain.Shared.Utils
{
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
        }

    }
}
