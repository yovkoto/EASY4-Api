namespace Light.Easy.Ds.Domain.Messages
{
    using System;
    using MassTransit;

    public class DownloadSignedPdfResponse
    {
        public Guid CorrelationId { get; set; }

        public string Name { get; set; } // the Filename

        public string Ref { get; set; }

        public MessageData<string> Base64PdfSigned { get; set; }
    }
}
