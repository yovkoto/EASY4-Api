using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.DigitalSigner.Api")]

namespace Light.Easy.DigitalSigner.BusinessLogic
{
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using QRCoder;

    internal class QrCodeGeneratorService : IQrCodeGeneratorService
    {
        public string GetQrCodeBase64(string externalOrderId)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(externalOrderId, QRCodeGenerator.ECCLevel.Q);
            Base64QRCode qrCode = new Base64QRCode(qrCodeData);
            string qrCodeImageAsBase64 = qrCode.GetGraphic(20);
            return qrCodeImageAsBase64;
        }
    }
}
