namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
    using MassTransit;

    public class EmailSenderConsumer : IConsumer<EmailSenderMessageRequest>
    {
        private readonly IEmailService emailService;

        public EmailSenderConsumer(IEmailService emailService)
        {
            this.emailService = emailService;
        }

        public async Task Consume(ConsumeContext<EmailSenderMessageRequest> context)
        {
            await this.emailService.SendEmailAsync(context.Message.EmailRequest);
            await context.RespondAsync(new EmailSenderMessageResponse());
        }
    }
}
