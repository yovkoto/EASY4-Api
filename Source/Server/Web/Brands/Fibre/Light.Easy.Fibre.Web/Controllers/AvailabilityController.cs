namespace Light.Easy.Fibre.Web.Controllers
{
    using Light.Easy.Domain.Web.Mvc.Extensions;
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
        }

        [HttpPost("[action]")]
        public void UploadAvailabilityRulesWorkbook(IFormFile fileUpload)
        {
            var bytes = fileUpload.GetBytesAsync().Result;

            fibreService.ProcessWorkBookUpload(WorkBookTypes.AvailabilityRules, bytes);
        }

        [HttpPost("[action]")]
        public void UploadInterpreterConfigWorkBook(IFormFile fileUpload)
        {
            var bytes = fileUpload.GetBytesAsync().Result;

            fibreService.ProcessWorkBookUpload(WorkBookTypes.AvailabilityRulesInterpreterConfig, bytes);
        }

        /// <summary>
        /// The Fibre UI fields rules retrieval endpoint.
        /// </summary>
        [HttpGet("[action]")]
        public AvailabilityResponse GetFibreFieldsRules()
        {
            return AvailabilityStaticResourcesShim.CachedFibreAvailabilityRulesResponse;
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
        public AvailabilityRules ReadAvailabilityRulesRowsFromStaticXLSX()
        {
            return TestEndpointsImplementation.ReadAvailabilityRulesRowsFromStaticXLSX();
        }

        [HttpGet("[action]")]
        public AvailabilityRules TestInterpreterStatic()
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
    }
}
