namespace Light.Easy.DigitalSigner.Api.Controllers
{
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using Light.Easy.DigitalSigner.Domain.Settings;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Options;
    using System;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class SignerController : ControllerBase
    {
        private readonly DigitalSignerSettings settings;
        private readonly IBus bus;

        public SignerController(IOptions<DigitalSignerSettings> settings, IBus bus)
        {
            this.settings = settings.Value;
            this.bus = bus;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate(SignStartRequest request)
        {
            request.CorrelationId = NewId.NextGuid();
            var client = this.bus.CreateRequestClient<SignStartRequestMessage>();
            using (var req = client.Create(new { request.CorrelationId, request.OrderId, request.Email, request.Gender, request.Firstname, request.Surname, request.Username, request.Pdf, request.Callback }))
            {
                var response = await req.GetResponse<SignStartResponse>();
                return this.Ok(response.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> OnFinal(string orderId, string @ref)
        {
            await this.bus.Publish<ISignCallbackMessage>(new { Ref = @ref });
            return this.Ok();
        }
    }
}
