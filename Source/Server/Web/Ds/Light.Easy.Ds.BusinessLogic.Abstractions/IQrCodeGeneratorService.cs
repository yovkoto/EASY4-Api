namespace Light.Easy.Ds.BusinessLogic.Abstractions
{
    public interface IQrCodeGeneratorService
    {
        string GetQrCodeBase64(string text);
    }
}
