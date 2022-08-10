namespace Light.Easy.Maps.Api.Controllers
{
    using Light.Easy.Maps.Domain;
    using Light.Easy.Maps.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [AllowAnonymous]
    [ApiController]
    [Route("[controller]")]
    public class GeoController : ControllerBase
    {
        private readonly IBus bus;

        public GeoController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpGet]
        public async Task<ActionResult> Get([FromQuery] GeocodeRequest request)
        {
            var client = this.bus.CreateRequestClient<IGeocodeRequestMessage>();


            using var req = client.Create(request);

            Response<GeocodeResponse> addrResponse = await req.GetResponse<GeocodeResponse>();

            return Ok(addrResponse.Message);
        }
    }
}
