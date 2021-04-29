namespace Light.Easy.Epos.Web.Controllers
{
    using Light.Easy.Epos.Domain;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.IO;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    [AllowAnonymous] // TODO secure it
    public class EposController : ControllerBase
    {
        private readonly IBus bus;
        private readonly ILogger<EposController> logger;

        public EposController(IBus bus, ILogger<EposController> logger)
        {
            this.bus = bus;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task MakeRequest(EposRequest<string> request)
        {
            await this.bus.Publish<IEposStartRequestMessage<string>>(new
            {
                CorrelationId = NewId.NextGuid(),
                request.Settings,
                request.Xml
            });
        }

        [HttpPost("[action]")]
        public async Task<Stream> MakeSyncRequest(EposRequest<string> request)
        {
            var client = this.bus.CreateRequestClient<IEposStartRequestMessage<string>>();
            using var req = client.Create(new
            {
                CorrelationId = NewId.NextGuid(),
                request.Settings,
                request.Xml
            });

            var response = await req.GetResponse<IEposResponseMessage>();
            return await response.Message.Xml.Value;
        }
    }
}
