namespace Light.Easy.Epos.Web.Controllers
{
    using Light.Easy.Epos.Domain;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;

    [Route("api/[controller]")]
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
        public async Task MakeRequest(string xmlRequest)
        {
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(xmlRequest));
            await this.bus.Publish<IEposRequest>(new
            {
                XmlStream = ms,
                Settings = new RequestSettings()
                {
                    Callback = async (responseStream) =>
                    {
                        byte[] data = new byte[2048];
                        int count;
                        StringBuilder sb = new StringBuilder();
                        while ((count = await responseStream.ReadAsync(data, 0, 2048)) != 0)
                        {
                            sb.Append(Encoding.UTF8.GetString(data));
                        }
                        this.logger.LogInformation($"EposResponse: {sb}");
                    },
                    DelaySecs = 2,
                    TimeoutSec = 30
                }
            });
        }
    }
}
