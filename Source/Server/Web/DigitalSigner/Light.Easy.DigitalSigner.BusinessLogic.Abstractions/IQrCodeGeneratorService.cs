namespace Light.Easy.DigitalSigner.BusinessLogic.Abstractions
{
    public interface IQrCodeGeneratorService
    {
        string GetQrCodeBase64(string text);
    }
}
