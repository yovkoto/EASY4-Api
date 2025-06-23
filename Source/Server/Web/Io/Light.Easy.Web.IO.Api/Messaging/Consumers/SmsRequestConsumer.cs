namespace Light.Easy.Web.IO.Api.Messaging.Consumers
{
    using System.Threading.Tasks;
    using JamaaTech.Smpp.Net.Lib;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Web.IO.Abstractions.Services;
    using Light.Easy.Web.IO.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class SmsRequestConsumer : IConsumer<ISmsRequest>
    {
        private readonly ISmsService smsService;
        private readonly ILogger logger;

        public SmsRequestConsumer(ISmsService smsService, ILogger<SmsRequestConsumer> logger)
        {
            this.smsService = smsService;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<ISmsRequest> context)
        {
            try
            {
                this.logger.LogDebug("TrySendSms: {Reciever}, {SmsText}", context.Message.Receiver, context.Message.Text);
                await this.smsService.Send(context.Message.Receiver, context.Message.Text);
                this.logger.LogDebug("SmsSend: {Reciever}, {SmsText}", context.Message.Receiver, context.Message.Text);
            }
            catch(SmppException ex)
            {
                this.logger.LogError("SmsSendError: {Exception}, {Reciever}, {ErrorCode}", ex.ToString(), context.Message.Receiver, ex.ErrorCode.ToString());
                throw;
            }
            catch (System.Exception ex)
            {
                this.logger.LogError("SmsSendError: {Exception}, {Reciever}", ex.ToString(), context.Message.Receiver);
                throw;
            }
        }
    }

    public class SmsRequestConsumerDefinition : BaseConsumerDefinition<SmsRequestConsumer>
    {
        public SmsRequestConsumerDefinition()
            : base(null, 1)
        {
        }
    }
}
