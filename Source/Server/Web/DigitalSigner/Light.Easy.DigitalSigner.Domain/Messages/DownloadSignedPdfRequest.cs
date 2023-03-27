namespace Light.Easy.DigitalSigner.Domain.Messages
{
    using System;

    public class DownloadSignedPdfRequest
    {
        public string Ref { get; set; }
        public string ExternalOderId { get; set; }
    }
}