namespace Light.Easy.Fibre.Web.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc.Extensions;
    using Light.Easy.Fibre.BusinessLogic.Abstractions;
    using Light.Easy.Fibre.BusinessLogic.Availability;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Enumerations;
    using Microsoft.AspNetCore.Mvc;
    using System.Runtime.CompilerServices;
    using System.Text;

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
        private async Task<ActionResult> HandleWorkBookUpload(IFormFile fileUpload, WorkBookTypes workBookType)
        {
            List<string> warnings;

            try
            {
                var bytes = await fileUpload.GetBytesAsync();

                fibreService.ProcessWorkBookUpload(workBookType, bytes, out warnings);
            }
            catch (ExcelProcessingExceptionBase epex)
            {
                return new BadRequestObjectResult($"Excel processing error: {epex.Message}");
            }

            var sb = new StringBuilder($"{workBookType} workbook successfully updated");

            if (warnings.Any())
            {
                sb.AppendLine(" with the following warning(s):");
                sb.AppendLine();

                foreach (var warning in warnings)
                {
                    sb.AppendLine(warning);
                }
            }

            return new OkObjectResult(sb.ToString());
        }


        [AuthorizeRoles(Roles.PortalAdministrator)]
        [HttpPost("[action]")]
        public async Task<ActionResult> UploadAvailabilityRulesWorkbook(IFormFile fileUpload)
        {
            return await HandleWorkBookUpload(fileUpload, WorkBookTypes.AvailabilityRules);
        }


        [AuthorizeRoles(Roles.PortalAdministrator)]
        [HttpPost("[action]")]
        public async Task<ActionResult> UploadInterpreterConfigWorkBook(IFormFile fileUpload)
        {
            return await HandleWorkBookUpload(fileUpload, WorkBookTypes.AvailabilityRulesInterpreterConfig);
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
        public AvailabilityResponse GetCombinationsStatic()
        {
            return AvailabilityStaticResourcesShim.ReadRulesFromStaticJson();
        }
    }
}
