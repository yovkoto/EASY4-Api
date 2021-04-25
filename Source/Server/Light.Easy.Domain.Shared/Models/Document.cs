namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;

    public class Document
    {
        public string Name { get; set; }

        public string Date { get; set; }

        public string ContentType { get; set; }

        /// <summary>
        /// represents the binary document as base64 string
        /// </summary>
        public string Content { get; set; }

        public EDocumentType Type { get; set; }
    }
}
