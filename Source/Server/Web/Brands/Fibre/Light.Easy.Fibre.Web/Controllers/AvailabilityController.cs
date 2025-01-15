namespace Light.Easy.Fibre.Web.Controllers
{
    using Light.Easy.Fibre.BusinessLogic.Abstractions;
    using Light.Easy.Fibre.BusinessLogic.Availability;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Light.Easy.Fibre.Domain.Enumerations;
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
            return TestEndpointsImplementation.ReadRulesFromStaticJson();
        }

        [HttpGet("[action]")]
        public AvailabilityRulesInterpreterConfig ReadRulesInterpreterConfigFromStaticXLSX()
        {
            return TestEndpointsImplementation.ReadAvailabilityRulesInterpreterConfigFromStaticXLSX();
        }

        [HttpGet("[action]")]
        public AvailabilityRulesRows ReadAvailabilityRulesRowsFromStaticXLSX()
        {
            return TestEndpointsImplementation.ReadAvailabilityRulesRowsFromStaticXLSX();
        }

        [HttpGet("[action]")]
        public AvailabilityRulesRows TestInterpreterStatic()
        {
            return TestEndpointsImplementation.TestInterpreterStaticXLSX();
        }

        [HttpGet("[action]")]
        public string[][] GetCombinationColumnsStatic()
        {
            return TestEndpointsImplementation.GetCombinationColumns();
        }


        [HttpGet("[action]")]
        public AvailabilityResponse GetCombinationsStatic()
        {
            return TestEndpointsImplementation.GetAvailabilityResponse();
        }

        /// <summary>
        /// The Fibre UI fields rules retrieval endpoint.
        /// </summary>
        [HttpGet("[action]")]       
        public AvailabilityResponse GetFibreFieldsRules()
        {
            return AvailabilityStaticResourcesShim.CachedFibreAvailabilityRulesResponse;
        }
    }
}
