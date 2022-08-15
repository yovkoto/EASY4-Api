namespace Light.Easy.Maps.Api.Controllers
{
    using Light.Easy.Maps.Domain;
    using Light.Easy.Maps.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class AutocompleteController : ControllerBase
    {
        private readonly IBus bus;

        public AutocompleteController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpGet]
        public async Task<ActionResult> Get([FromQuery] AutocompleteRequest request)
        {
            var client = this.bus.CreateRequestClient<AutocompleteRequest>();

            using var req = client.Create(request);

            Response<AutocompleteResponse> addrResponse = await req.GetResponse<AutocompleteResponse>();

            return Ok(addrResponse.Message);
        }
    }
}
