namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;

    public class EmailController(IEmailService emailService, IBus bus) : EasyBaseController
    {
        private readonly IEmailService emailService = emailService;

        [HttpPost]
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
