namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Net;
    using System.Threading.Tasks;
    using System.Xml;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("/lig/eecc/omc")]
    public class DocumentCallbackController : ControllerBase
    {
        private readonly ILogger<DocumentCallbackController> logger;
        private readonly ILigService ligService;

        public DocumentCallbackController(ILogger<DocumentCallbackController> logger, ILigService ligService)
        {
            this.logger = logger;
            this.ligService = ligService ?? throw new ArgumentNullException(nameof(ligService));
        }

        [HttpGet]
        public string Get()
        {
            return "ok";
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] XmlElement xmlElement)
        {
            return new ContentResult
            {
                Content = await ligService.SaveDocument(xmlElement),
                ContentType = "application/soap+xml",
                StatusCode = (int)HttpStatusCode.OK
            };
        }
    }
}
