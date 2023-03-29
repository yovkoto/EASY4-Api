namespace Light.Easy.DigitalSigner.Domain.Messages
{
    using System;

    public class DownloadSignedPdfResponse
    {
        public Guid CorrelationId { get; set; }
        public string Ref { get; set; }
        public string Base64PdfSigned { get; set; }
    }
}
