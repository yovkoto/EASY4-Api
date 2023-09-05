namespace Light.Easy.DigitalSigner.Domain.Dtos.IdNow
{
    using Light.Easy.Domain.Common.Attributes;

    public class DownloadSignedPdfResponseItem
    {
        public string Filename { get; set; }

        [LogReduce(LogLength = true)]
        public string Base64Data { get; set; }
    }
}
