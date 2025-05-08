namespace Light.Easy.Domain.Common.Models
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Utils;
    using MongoDB.Bson.Serialization.Attributes;
    using Newtonsoft.Json;

    /*
{"type":"http:\\\/\\\/www.w3.org\\\/Protocols\\\/rfc2616\\\/rfc2616-sec10.html",
"title":"Internal Server Error","status":500,"detail":"Unknown ServiceAddresses Error","request_id":"70e7d067-2e90-40d8-b261-89601f2161c5"}

{"status":400,"title":"SumsFacade: ValidateAddress returned error",
"type":"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html","detail":{"code":204,"title":"Adresse korrigiert","text":"","corrected_address":{"street":"Riehler Str.","zip":"50668","city":"Köln","house_number":"12"}},"context":{"magma_transaction_id":"MA_dVXIo0z4","transaction_id":"674c94f9-82e9-4131-b6a5-38680dba7a37"}}
*/

    public interface IApiError
    {
        int Status { get; set; }

        string Type { get; set; }

        string Title { get; set; }

        ApiErrorDetail Detail { get; set; }

        IEnumerable<string> ValidationErrors { get; set; }
    }

    public class ApiError : IApiError
    {
        public string Type { get; set; }

        public int Status { get; set; }

        public string Title { get; set; }

        public string Url { get; set; }

        [JsonConverter(typeof(ApiErrorDetailJsonConverter))]
        public ApiErrorDetail Detail { get; set; }

        [BsonIgnore]
        public object Inner { get; set; }

        public IEnumerable<string> ValidationErrors { get; set; }

        public static ApiError CreateInstance(string code, string message) => new ApiError()
        {
            Title = message,
            Detail = new ApiErrorDetail()
            {
                Code = code,
                Text = message
            }
        };
    }

    public class ApiErrorDetail
    {
        public string Code { get; set; }

        public string Title { get; set; }

        public string Text { get; set; }

        /// <summary>
        /// will provide additional infortmation to solve the problem e.g. pwtry counter.
        /// </summary>
        [BsonIgnore]
        public object Support { get; set; }
    }
}
