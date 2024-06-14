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

    public class EmailController(IEmailService emailService, IBus bus) : EasyBaseController
    {
        private readonly IEmailService emailService = emailService;

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SendEmail(SendEmailRequest emailRequest)
        {
            var client = bus.CreateRequestClient<EmailSenderMessageRequest>();

            using (var req = client.Create(new EmailSenderMessageRequest { EmailRequest = emailRequest, }, timeout: RequestTimeout.None))
            {
                var response = await req.GetResponse<EmailSenderMessageResponse>();
            }

            return Ok("Email sent successfully");
        }
    }
}
