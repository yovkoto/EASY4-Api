namespace Light.Easy.Gateway.Api.Controllers
{
    using Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class EmailController : EasyBaseController
    {
        private readonly IEmailService emailService;

        public EmailController(IEmailService emailService)
        {
            this.emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> SendEmail()
        {
            var emailModel = new EmailModel
            {
                To = "nzbate@gmail.com",
                Subject = "Test Email",
                Body = "<h1>This is a test email</h1><p>Sent from ASP.NET Core</p>"
            };

            await emailService.SendEmailAsync(emailModel);

            return Ok("Email sent successfully");
        }
    }
}
