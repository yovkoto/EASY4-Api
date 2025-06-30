namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
    using MassTransit;
    using System.Threading.Tasks;

    public class EmailSenderConsumer(IEmailService emailService) : IConsumer<EmailSenderMessageRequest>
    {
        public async Task Consume(ConsumeContext<EmailSenderMessageRequest> context)
        {
            await context.RespondAsync(await emailService.SendEmailAsync(context.Message.EmailRequest));
        }
    }
}
