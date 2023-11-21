namespace Light.Easy.DigitalSigner.Domain.Dtos.IdNow
{
    using Light.Easy.Domain.Common.Attributes;

    public class DownloadSignedPdfResponseItem
    {
        public string Filename { get; set; }

        // todo: [sm 2023-11-21] -> deserializing context e.g. - deserialize for log or for process tbd.
        // 2023-11-21 sm - deactivated since with this attribute we loose the pdf itself 
        // [LogReduce(LogLength = true)]
        public string Base64Data { get; set; }
    }
}
