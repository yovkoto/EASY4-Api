namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Net;
    using System.Threading.Tasks;
    using System.Xml;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    [ApiController]
    [Route("/lig/eecc/omc")]
    public class DocumentCallbackController : ControllerBase
    {
        private readonly ILigService ligService;

        public DocumentCallbackController(ILigService ligService)
        {
            this.ligService = ligService ?? throw new ArgumentNullException(nameof(ligService));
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
