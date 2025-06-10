namespace Light.Easy.Gateway.BusinessLogic
{
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections;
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
        private readonly string host;
        private readonly int port;
        private readonly string username;
        private readonly string password;

        public EmailService(string host, int port, string fromAddress, string username, string password)
        {
            smtpClient = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };
            this.fromAddress = fromAddress;
            this.host = host;
            this.port = port;
            this.username = username; 
            this.password = password;
        }

        public async Task<MailMessage> SendEmailAsync(SendEmailRequest emailRequest)
        {
            var execAssemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
                                   ?? throw new EasyException("Executive assemble path not found");
            var templateLayout = EEmailType.Layout.GetDescription() + ".html";

            var templateLayoutPath = Path.GetFullPath(Path.Combine(execAssemblyPath, @"..\..\..\StaticData\EmailTemplates\Shared",
                templateLayout));

            if (!File.Exists(templateLayoutPath))
                throw new EasyException(ErrorCodes.Internal.EmailTemplateNotFound,
                    $"Template: {templateLayoutPath} not found");

            var emailTemplateName = emailRequest.EmailType.GetDescription() + ".html";
            var emailTemplatePath =
                Path.GetFullPath(Path.Combine(execAssemblyPath, @"..\..\..\StaticData\EmailTemplates\", emailTemplateName));

            if (!File.Exists(emailTemplatePath))
                throw new EasyException(ErrorCodes.Internal.EmailTemplateNotFound,
                    $"Template: {emailTemplateName} not found");

            // fallback link just like in easy3
            if (emailRequest.Properties.Keys.FirstOrDefault(x => x.ToLower() == Email.Properties.Link) == null)
            {
                emailRequest.Properties.Add(Email.Properties.Link, Email.PropertyValues.Link);
            }

            var templateStringBuilder = new StringBuilder(await File.ReadAllTextAsync(emailTemplatePath));
            foreach (var kvp in emailRequest.Properties)
            {
                // used for templates which contain loops like LoadBalancerWarning.html
                if (!(kvp.Value is string) && kvp.Value is IEnumerable)
                {
                    var emailTemplatePartialName = emailRequest.EmailType.GetDescription() + "Partial.html";
                    var emailTemplatePartialPath = Path.GetFullPath(Path.Combine(execAssemblyPath,
                        @"..\..\..\StaticData\EmailTemplates\Partial\", emailTemplatePartialName));

                    if (!File.Exists(emailTemplatePath))
                        throw new EasyException(ErrorCodes.Internal.EmailTemplateNotFound,
                            $"Partial template: {emailTemplatePartialName} not found");

                    var templatePartialBuilder = new StringBuilder();

                    foreach (var item in kvp.Value)
                    {
                        templatePartialBuilder.Append(await File.ReadAllTextAsync(emailTemplatePartialPath));
                        foreach (var a in item)
                        {
                            templatePartialBuilder.Replace($"[[{a.Name.ToString().ToLower()}]]",
                                a.Value.Value.ToString());
                        }

                    }

                    templateStringBuilder.Replace($"[[{kvp.Key.ToLower()}]]", templatePartialBuilder.ToString());
                }
                else
                {
                    templateStringBuilder.Replace($"[[{kvp.Key.ToLower()}]]", kvp.Value);
                }
            }

            var stylesTemplatePath = Path.GetFullPath(Path.Combine(execAssemblyPath, @"..\..\..\StaticData\EmailTemplates\Styles\",
                Email.TemplateNames.Styles));

            if (!File.Exists(stylesTemplatePath))
                throw new EasyException(ErrorCodes.Internal.EmailTemplateNotFound,
                    $"Template: {Email.TemplateNames.Styles} not found");

            var layoutStringBuilder = new StringBuilder(File.ReadAllText(templateLayoutPath));
            layoutStringBuilder.Replace(Email.Placeholders.Style, File.ReadAllText(stylesTemplatePath));
            layoutStringBuilder.Replace(Email.Placeholders.Title,
                emailRequest.Properties.First(x => x.Key.ToLower() == Email.Properties.Title).Value);
            layoutStringBuilder.Replace(Email.Placeholders.Template, templateStringBuilder.ToString());

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromAddress),
                Subject = this.GetSubject(emailRequest.EmailType),
                Body = layoutStringBuilder.ToString(),
                IsBodyHtml = true
            };

            //mailMessage.To.Add(emailRequest.To);
            mailMessage.To.Add("yozdzhana@lightds.de");

            using (var smtp = new SmtpClient(host, port))
            {
                smtp.Credentials = new NetworkCredential(username, password);
                smtp.EnableSsl = true;

                await smtp.SendMailAsync(mailMessage);
            }
            
            return mailMessage;
        }

        private string GetSubject(EEmailType emailType)
        {
            return emailType switch
            {
                EEmailType.DeleteUser => "vf-EASY - Zugang wird gelöscht!",
                EEmailType.Layout => emailType.GetDescription(),
                EEmailType.CancellationRelease => "vf-EASY",
                EEmailType.CancellationReminder => "vf-EASY",
                EEmailType.Fraud => "vf-EASY",
                EEmailType.NginxRestart => "vf-EASY",
                EEmailType.Password => "vf-EASY",
                EEmailType.Password7Days => "vf-EASY - Kennwort läuft ab!",
                EEmailType.Raw => "vf-EASY",
                EEmailType.RawSubject => "vf-EASY",
                EEmailType.ResetPassword => "vf-EASY",
                EEmailType.TemoInitialOteloDyn => "vf-EASY - Temo",
                EEmailType.TemoInitialVfDyn => "vf-EASY - Temo",
                EEmailType.TemoReminderDyn => "vf-EASY - Temo",
                EEmailType.TemoReminderOteloDyn => "vf-EASY - Temo",
                EEmailType.TemoReminderVfDyn => "vf-EASY - Temo",
                EEmailType.Welcome => "vf-EASY",
                EEmailType.LoadBalancerWarning => "vf-EASY",
                _ => "vf-EASY"
            };
        }
    }
}
