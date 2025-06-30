namespace Light.Easy.Ds.Domain.Messages
{
    using MassTransit;
    using System;

    public class DownloadSignedPdfResponse
    {
        public Guid CorrelationId { get; set; }

        public string Name { get; set; }

        public string Ref { get; set; }

        public MessageData<string> Base64PdfSigned { get; set; }

        public bool SecurityCheckFailed { get; set; }
    }
}
