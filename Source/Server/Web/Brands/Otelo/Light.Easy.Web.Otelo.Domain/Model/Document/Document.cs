namespace Light.Easy.Web.Otelo.Domain.Model.Document
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;

    public class Document : DocumentDownload
    {
        [JsonProperty("document_identifier")]
        public string Id { get; set; }

        [JsonProperty("document_type")]
        [JsonConverter(typeof(StringEnumConverter))]
        public new EDocumentType Type { get; set; }

        [JsonProperty("content_type")]
        public new string ContentType { get; set; }

        public EOrderType orderType { get; set; }

        public string processId { get; set; }
    }

    public class DocumentList : BaseModelContext<string>, IContainsError
    {
        public List<Document> documents { get; set; }
    }
}
