namespace Light.Easy.Fibre.Web.Controllers
{
    using Light.Easy.Fibre.BusinessLogic.Abstractions;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Light.Easy.Fibre.Domain.Enumerations;
    using Light.Easy.Fibre.Web.StaticResources;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    public class AvailabilityController : Controller
    {
        private readonly IFibreService fibreService;
        private readonly ILogger<AvailabilityController> logger;

        public AvailabilityController(IFibreService fibreService, ILogger<AvailabilityController> logger)
        {
            this.fibreService = fibreService;
            this.logger = logger;

            this.fibreService.InitializeOnce();
        }

        private void ProcessUpload(IFormFile fileUpload, FileUploadTypes fileUploadType)
        {
            switch (fileUploadType)
            {
                case FileUploadTypes.Unknown:
                    break;
                case FileUploadTypes.Logic:
                    break;
                case FileUploadTypes.Parsing:
                    break;
                default:
                    throw new NotImplementedException($"Upload type {fileUploadType} not implemented.");
            }
        }

        [HttpPost("[action]")]
        public void UploadLogic(IFormFile fileUpload)
        {
            ProcessUpload(fileUpload, FileUploadTypes.Logic);
        }

        [HttpPost("[action]")]
        public void UploadParsing(IFormFile fileUpload)
        {
            ProcessUpload(fileUpload, FileUploadTypes.Parsing);
        }

        [HttpGet("[action]")]
        public AvailabilityResponse StaticRules()
        {
            return StaticResourcesShim.ReadRulesFromStaticJson();
        }

        [HttpGet("[action]")]
        public AvailabilityRulesInterpreterConfig ReadRulesInterpreterConfigFromStaticXLSX()
        {
            return StaticResourcesShim.ReadRulesInterpreterConfigFromStaticXLSX();
        }

        [HttpGet("[action]")]
        public AvailabilityRulesRows ReadAvailabilityRulesRowsFromStaticXLSX()
        {
            return StaticResourcesShim.ReadAvailabilityRulesRowsFromStaticXLSX();
        }
    }
}
