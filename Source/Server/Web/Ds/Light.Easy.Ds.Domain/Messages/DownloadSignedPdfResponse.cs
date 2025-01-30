namespace Light.Easy.Ds.Domain.Messages
{
    using System;
    using MassTransit;

    public class DownloadSignedPdfResponse
    {
        public Guid CorrelationId { get; set; }

        public string Name { get; set; }

        public string Ref { get; set; }

        public MessageData<string> Base64PdfSigned { get; set; }

        public bool SecurityCheckFailed { get; set; }
    }
}
