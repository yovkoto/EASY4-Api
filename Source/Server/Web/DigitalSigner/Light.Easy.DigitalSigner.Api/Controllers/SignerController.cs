namespace Light.Easy.DigitalSigner.Api.Controllers
{
    using Light.Easy.DigitalSigner.Domain.Settings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Options;

    [Route("[controller]")]
    [ApiController]
    public class SignerController : ControllerBase
    {
        private readonly DigitalSignerSettings settings;

        public SignerController(IOptions<DigitalSignerSettings> settings)
        {
            this.settings = settings.Value;
        }

        [AllowAnonymous]
        [HttpGet("[action]")]
        public IActionResult OnFinal(string orderId, string @ref)
        {
            // TODO: implement download of the signed document as we recieved this event and saving to blob maybe ?!?
            return this.Ok();
        }
    }
}
