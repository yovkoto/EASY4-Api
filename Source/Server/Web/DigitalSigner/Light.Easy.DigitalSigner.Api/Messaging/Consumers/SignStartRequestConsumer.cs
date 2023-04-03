namespace Light.Easy.DigitalSigner.Api.Messaging.Consumers
{
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public class SignStartRequestConsumer : IConsumer<SignStartRequestMessage>
    {
        private readonly ISignerService signerService;
        private readonly IQrCodeGeneratorService qrCodeService;
        private readonly ILogger<SignStartRequestConsumer> logger;

        public SignStartRequestConsumer(ISignerService signerService, IQrCodeGeneratorService qrCodeService, ILogger<SignStartRequestConsumer> logger)
        {
            this.signerService = signerService;
            this.qrCodeService = qrCodeService;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<SignStartRequestMessage> context)
        {
            try
            {
                var response = await this.signerService.SendSignRequest(context.Message);
                await context.Publish(new SignStartResponse()
                {
                    CorrelationId = context.Message.CorrelationId,
                    OrderId = context.Message.OrderId,
                    ExternalOrderId = response.ExternalOrderId,
                    QrCode = this.qrCodeService.GetQrCodeBase64(response.ExternalOrderId),
                    Status = 0
                });
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());
                await Task.Delay(2_000); // allow for the log to be send to logstash -> elastic -> kibana
                throw;
            }
        }
    }
}
