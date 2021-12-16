namespace Light.Easy.Epos.Web.Controllers
{
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.IO;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class EposController : ControllerBase
    {
        private readonly IBus bus;

        private readonly ILogger<EposController> logger;

        public EposController(IBus bus, ILogger<EposController> logger)
        {
            this.bus = bus;
            this.logger = logger;
        }

        [HttpPost]
        [AllowAnonymous] // TODO REMOVE THIS
        public async Task MakeRequest(IFormFile file)
        {
            await this.bus.Publish<IEposStartRequestMessage<Stream>>(new
            {
                CorrelationId = NewId.NextGuid(),
                Xml = file.OpenReadStream()
            });
        }
    }
}
