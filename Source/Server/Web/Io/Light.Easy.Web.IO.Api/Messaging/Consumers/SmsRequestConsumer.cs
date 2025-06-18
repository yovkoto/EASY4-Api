namespace Light.Easy.Web.IO.Api.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Web.IO.Abstractions.Services;
    using Light.Easy.Web.IO.Domain.Messages;
    using MassTransit;

    public class SmsRequestConsumer : IConsumer<ISmsRequest>
    {
        private readonly ISmsService smsService;

        public SmsRequestConsumer(ISmsService smsService)
        {
            this.smsService = smsService;
        }

        public Task Consume(ConsumeContext<ISmsRequest> context)
        {
            return this.smsService.Send(context.Message.Receiver, context.Message.Text);
        }
    }
}
