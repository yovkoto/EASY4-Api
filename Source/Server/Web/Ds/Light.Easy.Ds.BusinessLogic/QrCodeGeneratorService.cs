using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.Ds.Api")]

namespace Light.Easy.Ds.BusinessLogic
{
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using QRCoder;
    using System;

    internal class QrCodeGeneratorService : IQrCodeGeneratorService
    {
        public string GetQrCodeBase64(string externalOrderId)
        {
            //// Define the content of the QR code
            //string qrContent = externalOrderId;

            //// Create an instance of the QRCodeGenerator with the content and error correction level
            //var generator = new QRCodeGenerator();
            //var qrCodeData = generator.CreateQrCode(qrContent, ECCLevel.Q);  // ECC Level Q

            //// Set the size and margin for rendering
            //int pixelsPerModule = 10;
            //int quietZoneModules = 4;

            //// Calculate the final size of the QR code
            //int qrCodeSize = (qrCodeData.ModuleMatrix.Count + 2 * quietZoneModules) * pixelsPerModule;

            //// Create an SKBitmap for the QR code
            //using (var bitmap = new SKBitmap(qrCodeSize, qrCodeSize))
            //{
            //    using (var canvas = new SKCanvas(bitmap))
            //    {
            //        canvas.Clear(SKColors.White); // Background color (white)

            //        var blackBrush = new SKPaint
            //        {
            //            Color = SKColors.Black,
            //            Style = SKPaintStyle.Fill
            //        };

            //        // Draw the QR code modules (dark squares)
            //        for (int y = 0; y < qrCodeData.ModuleMatrix.Count; y++)
            //        {
            //            for (int x = 0; x < qrCodeData.ModuleMatrix.Count; x++)
            //            {
            //                if (qrCodeData.ModuleMatrix[y][x])
            //                {
            //                    // Draw a black square for each "true" module
            //                    var rect = new SKRect(
            //                        (x + quietZoneModules) * pixelsPerModule,
            //                        (y + quietZoneModules) * pixelsPerModule,
            //                        (x + quietZoneModules + 1) * pixelsPerModule,
            //                        (y + quietZoneModules + 1) * pixelsPerModule
            //                    );
            //                    canvas.DrawRect(rect, blackBrush);
            //                }
            //            }
            //        }
            //    }

            //    // Encode the bitmap to PNG and convert to Base64
            //    using (var image = SKImage.FromBitmap(bitmap))
            //    using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
            //    {
            //        return Convert.ToBase64String(data.ToArray());
            //    }
            //}

            //QRCodeGenerator qrGenerator = new QRCodeGenerator();
            //QRCodeData qrCodeData = qrGenerator.CreateQrCode(externalOrderId, ECCLevel.Q);
            //SkiaSharp.QrCode.
            //SkiaSharpQRCode qrCode = new SkiaSharpQRCode(qrCodeData);
            //SKBitmap qrCodeImage = qrCode.GetGraphic(20);

            //// You can now save the QR code as an image
            //using (var image = SKImage.FromBitmap(qrCodeImage))
            //using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
            //using (var stream = File.OpenWrite("qrcode.png"))
            //{
            //    data.SaveTo(stream);
            //}

            QRCodeGenerator qrGenerator = new QRCodeGenerator();

            QRCodeData qrCodeData = qrGenerator.CreateQrCode(externalOrderId, QRCodeGenerator.ECCLevel.Q);

            Base64QRCode qrCode = new Base64QRCode(qrCodeData);

            return qrCode.GetGraphic(20);
        }
    }
}