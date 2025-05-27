namespace Light.Easy.Domain.Shared.Models
{
    using System;
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;

    public class Document
    {
        public string Name { get; set; }

        public string Date { get; set; }

        public string ContentType { get; set; }

        /// <summary>
        /// represents the binary document as base64 string
        /// </summary>
        [JsonProperty("document")]
        public string Content { get; set; }

        public EDocumentType Type { get; set; }

        /// <summary>
        /// will be used in contractsummaryLig response
        /// </summary>
        public Guid? OrderId { get; set; }

        public string ContractSummaryId { get; set; }

        public string IdNowRemoteOrderId { get; set; }
    }

    public class KabelRequestTest
    {
        public string test { get; set; }
    }
}
