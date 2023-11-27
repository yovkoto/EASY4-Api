using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.Ds.Api")]

namespace Light.Easy.Ds.BusinessLogic
{
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using QRCoder;

    internal class QrCodeGeneratorService : IQrCodeGeneratorService
    {
        public string GetQrCodeBase64(string externalOrderId)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();

            QRCodeData qrCodeData = qrGenerator.CreateQrCode(externalOrderId, QRCodeGenerator.ECCLevel.Q);

            Base64QRCode qrCode = new Base64QRCode(qrCodeData);

            return qrCode.GetGraphic(20);
        }
    }
}