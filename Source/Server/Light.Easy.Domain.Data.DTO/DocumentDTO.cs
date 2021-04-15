namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Common.Enums;

    public class DocumentActionResultDTO : DocumentDTO, IContainsBinary
    {
        public byte[] binary { get; set; }
    }

    public class DocumentDTO : BaseModelContext<string>, IContainsError
    {

        public EDocumentType type { get; set; }

        /// <summary>
        /// Contains base64 data
        /// </summary>
        public string document { get; set; }

        public string contentType { get; set; }
    }
}
