namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    [ApiController]
    [Route("/vf/de/lig3/eecc/omc/CALLBACK-001/SendDocumentCallbackLIG-EP")]
    public class DocumentCallbackController : ControllerBase
    {
        private readonly ILogger<DocumentCallbackController> logger;
        private readonly ILigCallbackService ligCallbackService;

        public DocumentCallbackController(ILogger<DocumentCallbackController> logger, ILigCallbackService ligCallbackService)
        {
            this.logger = logger;
            this.ligCallbackService = ligCallbackService ?? throw new ArgumentNullException(nameof(ligCallbackService));
        }

        [HttpGet("{id}")]
        public async Task<bool> Get(string id)
        {
            // dont do this cause they write "Why are you requesting our callback"
            //return await this.ligCallbackService.GetDocumentCallback(id);
            return true;
        }

        [HttpPost]
        public string Post()
        {
            return "works";
        }
    }
}
