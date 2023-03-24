namespace Light.Easy.DigitalSigner.Domain.Messages
{
    public interface IDownloadSignedPdf
    {
        string ExternalOderId { get; set; }
    }
}