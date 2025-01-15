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
                case FileUploadTypes.RulesWorkbook:
                    break;
                case FileUploadTypes.InterpreterConfigWorkbook:
                    break;
                default:
                    throw new NotImplementedException($"Upload type {fileUploadType} not implemented.");
            }
        }

        [HttpPost("[action]")]
        public void UploadLogic(IFormFile fileUpload)
        {
            ProcessUpload(fileUpload, FileUploadTypes.RulesWorkbook);
        }

        [HttpPost("[action]")]
        public void UploadParsing(IFormFile fileUpload)
        {
            ProcessUpload(fileUpload, FileUploadTypes.InterpreterConfigWorkbook);
        }

        [HttpGet("[action]")]
        public AvailabilityResponse StaticRules()
        {
            return StaticResourcesShim.ReadRulesFromStaticJson();
        }

        [HttpGet("[action]")]
        public AvailabilityRulesInterpreterConfig ReadRulesInterpreterConfigFromStaticXLSX()
        {
            return StaticResourcesShim.ReadAvailabilityRulesInterpreterConfigFromStaticXLSX();
        }

        [HttpGet("[action]")]
        public AvailabilityRulesRows ReadAvailabilityRulesRowsFromStaticXLSX()
        {
            return StaticResourcesShim.ReadAvailabilityRulesRowsFromStaticXLSX();
        }

        [HttpGet("[action]")]
        public AvailabilityRulesRows TestInterpreterStatic()
        {
            return StaticResourcesShim.TestInterpreterStaticXLSX();
        }

        [HttpGet("[action]")]
        public string[][] GetCombinationColumnsStatic()
        {
            return StaticResourcesShim.GetCombinationColumns();
        }


        [HttpGet("[action]")]
        public AvailabilityResponse GetCombinationsStatic()
        {
            return StaticResourcesShim.GetAvailabilityResponse();
        }

        /// <summary>
        /// The Fibre UI fields rules retrieval endpoint.
        /// </summary>
        [HttpGet("[action]")]       
        public AvailabilityResponse GetFibreFieldsRules()
        {
            return StaticResourcesShim.GetAvailabilityResponse();
        }
    }
}
