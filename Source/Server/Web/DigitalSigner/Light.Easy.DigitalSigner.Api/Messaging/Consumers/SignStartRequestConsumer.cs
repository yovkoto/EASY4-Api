namespace Light.Easy.DigitalSigner.Api.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using Light.Easy.Domain.Data.DTO;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    public class SignStartRequestConsumer : IConsumer<SignStartRequestMessage>
    {
        private readonly ISignerService signerService;
        private readonly IQrCodeGeneratorService qrCodeService;
        private readonly ILogger<SignStartRequestConsumer> logger;
        private readonly IEasyHelperService easyService;

        public SignStartRequestConsumer(
            ISignerService signerService,
            IQrCodeGeneratorService qrCodeService, 
            IEasyHelperService easyService,
            ILogger<SignStartRequestConsumer> logger)
        {
            this.signerService = signerService;
            this.qrCodeService = qrCodeService;
            this.easyService = easyService;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<SignStartRequestMessage> context)
        {
            try
            {
                var response = await this.signerService.SendSignRequest(context.Message);

                var qrcode = this.qrCodeService.GetQrCodeBase64(response.ExternalOrderId);

                await context.Publish(new SignStartResponse()
                {
                    OrderId = context.Message.OrderId,
                    ExternalOrderId = response.ExternalOrderId,
                    QrCode = qrcode,
                    Status = 0,
                });

                // just in case.
                /*
                var orderRes = this.easyService.AddDocumentsToOrderSysAsync(Guid.Parse(response.ExternalOrderId), new System.Collections.Generic.List<Easy.Domain.Data.DTO.DocumentDTO>()
                {
                    new DocumentDTO()
                    {
                        Name = "qrcode.png",
                        Type = Easy.Domain.Common.Enums.EDocumentType.IdQrCode,
                        Content = qrcode,
                        ContentType = HttpContentType.ImageJpeg,
                    }
                });
                */
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());

                await Task.Delay(2_000); // allow for the log to be send to logstash -> elastic -> kibana

                throw ex;
            }
        }
    }
}
