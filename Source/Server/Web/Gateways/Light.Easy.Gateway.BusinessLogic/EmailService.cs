namespace Light.Easy.Gateway.BusinessLogic
{
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
    using System.Net.Mail;
    using System.Net;
    using System.Threading.Tasks;

    public class EmailService : IEmailService
    {
        private readonly SmtpClient smtpClient;
        private readonly string fromAddress;

        public EmailService(string host, int port, string fromAddress, string username, string password)
        {
            smtpClient = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };
            this.fromAddress = fromAddress;
        }

        public async Task SendEmailAsync(EmailModel emailModel)
        {
            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromAddress),
                Subject = emailModel.Subject,
                Body = emailModel.Body,
                IsBodyHtml = emailModel.IsBodyHtml
            };
            mailMessage.To.Add(emailModel.To);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
