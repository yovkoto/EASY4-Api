namespace Light.Easy.DigitalSigner.Domain.Dtos.IdNow
{
    using Light.Easy.Domain.Shared.Attributes;

    public class DownloadSignedPdfResponseItem
    {
        public string Filename { get; set; }

        [LogReduce(LogLenght = true)]
        public string Base64Data { get; set; }
    }
}
