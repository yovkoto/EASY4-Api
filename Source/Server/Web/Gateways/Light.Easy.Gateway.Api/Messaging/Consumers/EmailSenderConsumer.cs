namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
    using MassTransit;

    public class EmailSenderConsumer(IEmailService emailService) : IConsumer<EmailSenderMessageRequest>
    {
        public async Task Consume(ConsumeContext<EmailSenderMessageRequest> context)
        {
            await emailService.SendEmailAsync(context.Message.EmailRequest);
            await context.RespondAsync(new EmailSenderMessageResponse());
        }
    }
}
