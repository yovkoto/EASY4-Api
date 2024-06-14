namespace Light.Easy.Gateway.BusinessLogic
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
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
            var execAssemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
                                   ?? throw new EasyException("Executive assemble path not found");
            var templateLayout = EEmailType.Layout.GetDescription() + ".html";

            var templateLayoutPath = Path.Combine(execAssemblyPath, "../../../StaticData/EmailTemplates/Shared",
                templateLayout);

            if (!File.Exists(templateLayoutPath))
                throw new EasyException(ErrorCodes.Internal.EmailTemplateNotFound,
                    $"Template: {templateLayoutPath} not found");

            var emailTemplateName = emailRequest.EmailType.GetDescription() + ".html";
            var emailTemplatePath =
                Path.Combine(execAssemblyPath, @"../../../StaticData/EmailTemplates/", emailTemplateName);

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
                    var emailTemplatePartialPath = Path.Combine(execAssemblyPath,
                        @"../../../StaticData/EmailTemplates/Partial/", emailTemplatePartialName);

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

            var stylesTemplatePath = Path.Combine(execAssemblyPath, "../../../StaticData/EmailTemplates/Styles/",
                Email.TemplateNames.Styles);

            if (!File.Exists(stylesTemplatePath))
                throw new EasyException(ErrorCodes.Internal.EmailTemplateNotFound,
                    $"Template: {Email.TemplateNames.Styles} not found");

            var layoutStringBuilder = new StringBuilder(File.ReadAllText(templateLayoutPath));
            layoutStringBuilder.Replace(Email.Placeholders.Style, File.ReadAllText(stylesTemplatePath));
            layoutStringBuilder.Replace(Email.Placeholders.Title,
                emailRequest.Properties.Keys.First(x => x.ToLower() == Email.Properties.Title));
            layoutStringBuilder.Replace(Email.Placeholders.Template, templateStringBuilder.ToString());

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromAddress),
                Subject = emailRequest.EmailType.GetDescription(),
                Body = layoutStringBuilder.ToString(),
                IsBodyHtml = true
            };
            mailMessage.To.Add(emailRequest.To);
            try
            {
                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                var b = ex;
            }
        }
    }
}
