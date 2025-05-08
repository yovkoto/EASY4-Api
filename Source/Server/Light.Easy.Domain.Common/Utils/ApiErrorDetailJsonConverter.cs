namespace Light.Easy.Domain.Common.Utils
{
    using System;
    using Light.Easy.Domain.Common.Models;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class ApiErrorDetailJsonConverter : JsonConverter<ApiErrorDetail>
    {
        /*
        {"type":"http:\\\/\\\/www.w3.org\\\/Protocols\\\/rfc2616\\\/rfc2616-sec10.html",
        "title":"Internal Server Error","status":500,"detail":"Unknown ServiceAddresses Error","request_id":"70e7d067-2e90-40d8-b261-89601f2161c5"}

        {"status":400,"title":"SumsFacade: ValidateAddress returned error",
        "type":"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html","detail":{"code":204,"title":"Adresse korrigiert","text":"","corrected_address":{"street":"Riehler Str.","zip":"50668","city":"Köln","house_number":"12"}},"context":{"magma_transaction_id":"MA_dVXIo0z4","transaction_id":"674c94f9-82e9-4131-b6a5-38680dba7a37"}}
        */

        // Note the difference between the two: In the first case, "Detail" is a simple string; but in the second, it's an object (Corresponding class: ApiDetailError).
        // The idea is, if detail is a string, instantiate an ApiDetailError with it as a the Text,
        // otherwise, rely on the default deserialization.
        public override ApiErrorDetail ReadJson(JsonReader reader, Type objectType, ApiErrorDetail existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var token = JToken.Load(reader);

            if (token.Type == JTokenType.String)
            {
                return new ApiErrorDetail()
                {
                    Text = token.Value<string>()
                };
            }

            // Missing values throw off the serializer, e.g.:
            // "Unexpected token while deserializing object: EndObject. Path 'detail'"
            var preivousNullValueHandling = serializer.NullValueHandling;
            var previousDefaultValueHandling = serializer.DefaultValueHandling;

            serializer.NullValueHandling = NullValueHandling.Ignore;
            serializer.DefaultValueHandling = DefaultValueHandling.Ignore;

            var result = serializer.Deserialize<ApiErrorDetail>(reader);

            serializer.NullValueHandling = preivousNullValueHandling;
            serializer.DefaultValueHandling = previousDefaultValueHandling;

            return result;
        }

        public override void WriteJson(JsonWriter writer, ApiErrorDetail value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value);
        }
    }
}
