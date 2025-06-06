namespace Light.Easy.Gateway.Abstractions
{
    using Domain.Email;
    using System.Net.Mail;
    using System.Threading.Tasks;

    public interface IEmailService
    {
        Task<MailMessage> SendEmailAsync(SendEmailRequest emailModel);
    }
}
