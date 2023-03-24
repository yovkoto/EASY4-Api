namespace Light.Easy.DigitalSigner.Domain.Messages
{
    public class DownloadSignedPdfResponse
    {
        public string Ref { get; set; }
        public string Base64PdfSigned { get; set; }
    }
}
