namespace Light.Easy.DigitalSigner.Domain.Messages
{
    using MassTransit;
    using System;

    public class DownloadSignedPdfResponse
    {
        public Guid CorrelationId { get; set; }
        public string Ref { get; set; }
        public MessageData<string> Base64PdfSigned { get; set; }
    }
}
