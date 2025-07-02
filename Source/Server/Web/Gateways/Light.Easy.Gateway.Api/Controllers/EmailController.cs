namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Domain.Email;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class EmailController(IEmailService emailService, IBus bus) : EasyBaseController
    {
        private readonly IEmailService emailService = emailService;

        [HttpPost]
        public async Task<IActionResult> SendEmail(SendEmailRequest emailRequest)
        {
            var client = bus.CreateRequestClient<EmailSenderMessageRequest>();

            using (var req = client.Create(new EmailSenderMessageRequest { EmailRequest = emailRequest, }, timeout: RequestTimeout.None))
            {
                return this.Ok(await req.GetResponse<EmailSenderMessageResponse>());
            }
        }
    }
}
