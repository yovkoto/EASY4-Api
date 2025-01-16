namespace Light.Easy.Fibre.Web.Controllers
{
    using Light.Easy.Domain.Web.Mvc.Extensions;
    using Light.Easy.Fibre.BusinessLogic.Abstractions;
    using Light.Easy.Fibre.BusinessLogic.Availability;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Enumerations;
    using Microsoft.AspNetCore.Mvc;
    using System.Runtime.CompilerServices;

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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private ActionResult HandleWorkBookUpload(IFormFile fileUpload, WorkBookTypes workBookType)
        {
            try
            {
                var bytes = fileUpload.GetBytesAsync().Result;

                fibreService.ProcessWorkBookUpload(workBookType, bytes);
            }
            catch (ExcelProcessingException epex)
            {
                return new BadRequestObjectResult($"Excel processing error: {epex.Message}.");
            }

            return new OkObjectResult($"{workBookType} workbook successfully updated.");
        }

        [HttpPost("[action]")]
        public ActionResult UploadAvailabilityRulesWorkbook(IFormFile fileUpload)
        {
            return HandleWorkBookUpload(fileUpload, WorkBookTypes.AvailabilityRules);
        }

        [HttpPost("[action]")]
        public ActionResult UploadInterpreterConfigWorkBook(IFormFile fileUpload)
        {
            return HandleWorkBookUpload(fileUpload, WorkBookTypes.AvailabilityRulesInterpreterConfig);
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
