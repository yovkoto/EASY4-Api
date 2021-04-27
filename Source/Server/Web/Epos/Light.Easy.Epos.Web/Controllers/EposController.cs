namespace Light.Easy.Epos.Web.Controllers
{
    using Light.Easy.Epos.Domain;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using System.Xml.XPath;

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
        [AllowAnonymous] // TODO secure it
        public async Task MakeRequest(string xmlRequest)
        {
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(xmlRequest));
            await this.bus.Publish<IEposStartRequest>(new
            {
                XmlStream = ms,
                OrderId = GetOrderIdFromXml(xmlRequest),
                Settings = new RequestSettings()
                {
                    DelaySecs = 2,
                    TimeoutSec = 30
                }
            });
        }

        private string GetOrderIdFromXml(string rawXml)
        {
            XDocument doc = XDocument.Parse(rawXml);

            string orderId = doc.XPathSelectElement("//requests//orderId").Value;
            return orderId;
        }
    }
}
