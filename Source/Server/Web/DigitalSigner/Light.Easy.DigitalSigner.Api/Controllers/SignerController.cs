namespace Light.Easy.DigitalSigner.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using Light.Easy.DigitalSigner.Domain.Settings;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    [Route("[controller]")]
    [ApiController]
    public class SignerController : ControllerBase
    {
        private readonly DigitalSignerSettings settings;
        private readonly IBus bus;
        private readonly ILogger<SignerController> logger;

        public SignerController(IOptions<DigitalSignerSettings> settings, IBus bus, ILogger<SignerController> logger)
        {
            this.settings = settings.Value;
            this.bus = bus;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate(SignStartRequest request)
        {
            this.logger.LogInformation($"Signer Initiate called: {request.OrderId}");

            var client = this.bus.CreateRequestClient<SignStartRequestMessage>();

            using (var req = client.Create(new { request.OrderId, request.Email, request.Gender, request.Firstname, request.Surname, request.Username, request.Pdf, request.Callback }))
            {
                var response = await req.GetResponse<SignStartResponse>();
                return this.Ok(response.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> OnFinal(string orderId, string @ref)
        {
            this.logger.LogInformation($"Signer OnFinal: {orderId} {@ref}");

            await this.bus.Publish<ISignCallbackMessage>(new { Ref = @ref });

            return this.Ok();
        }
    }
}
