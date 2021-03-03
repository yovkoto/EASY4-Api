namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Newtonsoft.Json;

    /// <summary>
    /// Response from api
    /// </summary>
    public class OrderDocument
    {
        public string document { get; set;}

        [JsonProperty("content_type")]
        public string contentType { get; set; }
    }

    /// <summary>
    /// Model used to get a document from the api
    /// </summary>
    public class Document
    {
        public EOrderType orderType { get; set; }

        public string processId { get; set; }

        public string msisdn { get; set; }
    }
}
