namespace Light.Easy.Osf.Api.Controllers
{
    using System;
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
        public async Task<bool> Post([FromBody] XmlElement xmlElement)
        {
            this.logger.LogInformation("Recieved callback");
            bool ok = await this.ligService.SaveDocument(xmlElement);
            return ok;
//            return @"<soap:Envelope xmlns:soap="http://www.w3.org/2003/05/soap-envelope" xmlns:apap="http://www.vodafone.de/ESB/Service/EAI/Routing/CallbackStatusService/CallbackStatusService-001">
//    <soap:Header/>
//    <soap:Body>
//        <apap:UpdateCallbackStatusResponse>
//            <apap:resultCode>OK</apap:resultCode>
//        </apap:UpdateCallbackStatusResponse>
//    </soap:Body>
//</soap:Envelope>
//";
        }
    }
}
