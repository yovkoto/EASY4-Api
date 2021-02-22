namespace Light.Easy.Osf.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("/vf/de/lig3/eecc/omc/CALLBACK-001/SendDocumentCallbackLIG-EP")]
    public class DocumentCallbackController : ControllerBase
    {
        private readonly ILogger<DocumentCallbackController> logger;

        public DocumentCallbackController(ILogger<DocumentCallbackController> logger)
        {
            this.logger = logger;
        }

        [HttpGet]
        public string Get()
        {
            return "works";
        }

        [HttpPost]
        public string Post()
        {
            return "works";
        }
    }
}
