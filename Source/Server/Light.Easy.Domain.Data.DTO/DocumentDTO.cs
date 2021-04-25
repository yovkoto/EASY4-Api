namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Common.Enums;

    public class DocumentActionResultDTO : DocumentDTO, IContainsBinary
    {
        public byte[] Binary { get; set; }
    }

    public class DocumentDTO : BaseModelContext<string>, IContainsError
    {

        public EDocumentType Type { get; set; }

        /// <summary>
        /// Contains base64 data
        /// </summary>
        public string content { get; set; }

        public string ContentType { get; set; }
    }
}
