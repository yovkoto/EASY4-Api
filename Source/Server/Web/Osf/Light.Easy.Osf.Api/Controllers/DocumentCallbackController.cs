namespace Light.Easy.Osf.Api.Controllers
{
    using System.Net;
    using System.Threading.Tasks;
    using System.Xml;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [AllowAnonymous]
    // [ServiceFilter(typeof(ClientIpCheckActionFilter))] // TODO ALLOW ONLY THE NEEDED IPS HERE VIA APPSETTINGS.JSON
    [ApiController]
    [Route("/lig/eecc/omc")]
    public class DocumentCallbackController : ControllerBase
    {
        private readonly ILigService ligService;
        private readonly ILogger<DocumentCallbackController> logger;

        public DocumentCallbackController(ILigService ligService, ILogger<DocumentCallbackController> logger)
        {
            this.ligService = ligService;
            this.logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] XmlElement xmlElement)
        {
            this.logger.LogInformation($"Client IP: {HttpContext.Connection.RemoteIpAddress}");

            this.logger.LogInformation("Recieved callback: " + xmlElement.OuterXml);

            var cs = new ContentResult
            {
                Content = await ligService.SaveDocumentCallback(xmlElement),
                ContentType = "application/soap+xml",
                StatusCode = (int)HttpStatusCode.OK
            };

            cs.Content = null;

            return cs;
        }
    }
}
