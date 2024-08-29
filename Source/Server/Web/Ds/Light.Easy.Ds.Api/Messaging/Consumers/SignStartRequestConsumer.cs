namespace Light.Easy.Ds.Api.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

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

                if (response.Error != null)
                {
                    await context.Publish(new SignStartResponse
                    {
                        OrderId = context.Message.OrderId,
                        ExternalOrderId = default(Guid).ToString(),
                        QrCode = string.Empty,
                        Status = 0,
                        Error = response.Error,
                    });
                    return;
                }

                var qrcode = this.qrCodeService.GetQrCodeBase64(response.ExternalOrderId);

                await context.Publish(new SignStartResponse()
                {
                    OrderId = context.Message.OrderId,
                    ExternalOrderId = response.ExternalOrderId,
                    QrCode = qrcode,
                    Status = 0,
                });
            }
            catch (EasyException ex)
            {
                this.logger.LogError($"{nameof(SignStartRequestConsumer)} failed {ex.ToString()}");

                throw new Exception(JsonConvert.SerializeObject(ex.ToApiError()));
            }
            catch (Exception ex)
            {
                this.logger.LogError($"{nameof(SignStartRequestConsumer)} failed {ex.ToString()}");

                await Task.Delay(2_000); // allow for the log to be send to logstash -> elastic -> kibana

                throw;
            }
        }
    }
}
