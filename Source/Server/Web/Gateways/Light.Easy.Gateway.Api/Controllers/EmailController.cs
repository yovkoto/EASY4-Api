namespace Light.Easy.Gateway.Api.Controllers
{
    using Easy.Domain.Web.Mvc;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.BusinessLogic;
    using Light.Easy.Gateway.Domain.Email;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class EmailController : EasyBaseController
    {
        private readonly IEmailService emailService;
        private readonly IBus bus;

        public EmailController(IEmailService emailService, IBus bus)
        {
            this.emailService = emailService;
            this.bus = bus;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SendEmail(SendEmailRequest emailRequest)
        {
            //var emailModel = new EmailModel
            //{
            //    To = "georgip@lightds.de",
            //    Subject = "Test Email",
            //    Body = "<h1>This is a test email</h1><p>Sent from ASP.NET Core</p>"
            //};

            var client = this.bus.CreateRequestClient<EmailSenderMessageRequest>();

            using (var req = client.Create(new EmailSenderMessageRequest { EmailRequest = emailRequest, }, timeout: RequestTimeout.None))
            {
                var response = await req.GetResponse<EmailSenderMessageResponse>();
            }

            return Ok("Email sent successfully");
        }
    }
}
