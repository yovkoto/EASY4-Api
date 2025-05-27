namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;

    public class DocumentActionResultDTO : DocumentDTO, IContainsBinary
    {
        public byte[] Binary { get; set; }
    }

    public class DocumentDTO : BaseModelContext<string>, IContainsError
    {
        public DocumentDTO()
        {
            this.Metadata = new DocumentMetadata();
        }

        public EDocumentType Type { get; set; }

        /// <summary>
        /// Contains base64 data.
        /// </summary>
        [LogReduce(LogLength = true)]
        public string Content { get; set; }

        public string ContentType { get; set; }

        public DocumentMetadata Metadata { get; set; }

        public string IdNowRemoteOrderId { get; set; }
    }

    public class DocumentMetadata
    {
        public int FileSizeInBytes { get; set; }
    }
}
