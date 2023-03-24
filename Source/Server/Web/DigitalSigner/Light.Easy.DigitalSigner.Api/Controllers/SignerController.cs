namespace Light.Easy.DigitalSigner.Api.Controllers
{
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Settings;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Options;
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

        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> OnFinal(string orderId, string @ref)
        {
            await this.bus.Publish<SignStartCallback>(new SignStartCallback() { ExternalOderId = orderId, Ref = @ref });
            // TODO: implement download of the signed document as we recieved this event and saving to blob maybe ?!?
            return this.Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Sign(SignStartRequest request)
        {
            var client = this.bus.CreateRequestClient<SignStartRequest>();
            using (var req = client.Create(request))
            {
                var response = await req.GetResponse<SignStartResponse>();
                // bus.Publish<SignStartRequest>(request);
                // TODO: implement send put order via bus to id-now
                return this.Ok(response.Message);
            }
        }
    }
}
