namespace Light.Easy.Gateway.BusinessLogic
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Mail;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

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

        public async Task SendEmailAsync(SendEmailRequest emailRequest)
        {
            var execAssemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var templateLayout = EEmailType.Layout.GetDescription() + ".html";
            
            var templateLayoutPath = Path.Combine(execAssemblyPath, "../../../StaticData/EmailTemplates/Shared", templateLayout);

            if (!File.Exists(templateLayoutPath))
                throw new EasyException(ErrorCodes.Internal.EmailTemplateNotFound, $"Template: {templateLayoutPath} not found");

            var emailTemplateName = emailRequest.EmailType.GetDescription() + ".html";
            var emailTemplatePath = Path.Combine(execAssemblyPath, @"../../../StaticData/EmailTemplates/", emailTemplateName);

            if (!File.Exists(emailTemplatePath))
                throw new EasyException(ErrorCodes.Internal.EmailTemplateNotFound, $"Template: {emailTemplateName} not found");

            // fallback link just like in easy3
            if (emailRequest.Properties.Keys.FirstOrDefault(x => x.ToLower() == Email.Properties.Link) == null)
            {
                emailRequest.Properties.Add(Email.Properties.Link, Email.PropertyValues.Link);
            }

            var templateStringBuilder = new StringBuilder(File.ReadAllText(emailTemplatePath));
            foreach (var item in emailRequest.Properties)
            {
                templateStringBuilder.Replace($"[[{item.Key.ToLower()}]]", item.Value);
            }

            var stylesTemplatePath = Path.Combine(execAssemblyPath, "../../../StaticData/EmailTemplates/Styles/", Email.TemplateNames.Styles);

            if (!File.Exists(stylesTemplatePath))
                throw new EasyException(ErrorCodes.Internal.EmailTemplateNotFound, $"Template: {Email.TemplateNames.Styles} not found");

            var layoutStringBuilder = new StringBuilder(File.ReadAllText(templateLayoutPath));
            layoutStringBuilder.Replace(Email.Placeholders.Style, File.ReadAllText(stylesTemplatePath));
            layoutStringBuilder.Replace(Email.Placeholders.Title, emailRequest.Properties.Keys.First(x => x.ToLower() == Email.Properties.Title));
            layoutStringBuilder.Replace(Email.Placeholders.Template, templateStringBuilder.ToString());

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromAddress),
                Subject = emailRequest.EmailType.GetDescription(),
                Body = layoutStringBuilder.ToString(),
                IsBodyHtml = true
            };
            mailMessage.To.Add(emailRequest.To);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
