namespace Light.Easy.Fibre.Web.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc.Extensions;
    using Light.Easy.Fibre.BusinessLogic;
    using Light.Easy.Fibre.BusinessLogic.Abstractions;
    using Light.Easy.Fibre.BusinessLogic.Clients;
    using Light.Easy.Fibre.BusinessLogic.ExternalResponseProcessors;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Enumerations;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class AvailabilityController : Controller
    {
        private readonly IFibreService fibreService;
        private readonly TivanoBrandServiceClient tivanoBrandServiceClient;
        private readonly ILogger<AvailabilityController> logger;

        public AvailabilityController(
                                        IFibreService fibreService,
                                        IBrandContainerService tivanoBrandServiceClient,
                                        ILogger<AvailabilityController> logger
                                      )
        {
            this.fibreService = fibreService;
            this.tivanoBrandServiceClient = (TivanoBrandServiceClient)tivanoBrandServiceClient;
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

        private async Task<IActionResult> GetAvailability(OperationContext context, Brands? brand)
        {
            try
            {
                return
                    await EasyWrapper<AvailabilityResponseRaw>.RunAutoAsync<AvailabilityResponseRaw, object>
                    (
                        async () =>
                        {
                            var responseRaw = await tivanoBrandServiceClient.GetAvailabilityAsync(context);

                            //MS 19.03.2025: There is a Swagger issue when using the product category enumeration
                            //directly. Swagger only offers the XML/Json string values (e.g., FIB, DSL),
                            //however, the supported values are the ToString() equivalents (Fibre, Dsl).
                            //The current workaround is a separate enum;
                            //
                            //Should newer versions of Swagger offer the correct values, delete one of the enums.

                            var productCategory
                                = brand.HasValue
                                ? (ProductCategories)brand
                                : ProductCategories.Fibre;

                            var loadAvailabilityCombination = productCategory == ProductCategories.Fibre;

                            var processor = new AvailabilityResponseProcessor(
                                                                                responseRaw,
                                                                                productCategory: productCategory,
                                                                                loadAvailabilityCombination: loadAvailabilityCombination
                                                                              );
                            processor.Process();

                            var result = processor.Result;

                            return result;
                        },
                        null,
                        null
                    );
            }
            catch (ExcelProcessingExceptionBase epex)
            {
                return new BadRequestObjectResult($"Excel processing error: {epex.Message}");
            }
            catch (Exception e)
            {
                logger.LogError(e, $"{nameof(GetAvailability)}: General error.");

                return new BadRequestObjectResult($"General error: {e.Message}");
            }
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

        [AuthorizeRoles(Roles.PortalAdministrator)]
        [HttpGet("[action]")]
        public async Task<ActionResult> GetInterpretedRulesXLSX()
        {
            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            try
            {
                var bytes = StaticResourcesShim.CachedInterpretedRulesXLSXBytes;

                var result = new FileContentResult(bytes, contentType)
                {
                    FileDownloadName = $"Interpreted Fibre Availability Rules {StaticResourcesShim.GetFileNameTimeStamp()}.xlsx"
                };

                return result;
            }
            catch (ExcelProcessingExceptionBase epex)
            {
                return new BadRequestObjectResult($"Excel processing error: {epex.Message}");
            }
        }

        [HttpGet("[action]")]
        public AvailabilityCombinationsResponse GetFibreFieldsRules()
        {
            var combinations = StaticResourcesShim.CachedAvailabilityCombinations;

            return new AvailabilityCombinationsResponse()
            {
                Combinations = combinations
            };
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAvailabilityForAddress(Address address, [FromQuery] Brands? brand)
        {
            var ctx = OperationContext.CreateInstanceFromHttp(this.HttpContext);
            ctx.Model = address;

            return await GetAvailability(ctx, brand);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAvailability(OperationContextTyped<Address> context, [FromQuery] Brands? brand)
        {
            var ctx = context.Unwrap(this.HttpContext);

            return await GetAvailability(ctx, brand);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ValidateOrderConstraints(ValidateOrderConstraintsRequest dto)
        {
            return
                await EasyWrapper<ValidateOrderConstraintsResponse>.RunAutoAsync<ValidateOrderConstraintsResponse, ValidateOrderConstraintsResponse>
                (
                    async () =>
                    {
                        var oc = OperationContext.CreateInstanceFromHttp(this.HttpContext);
                        oc.Model = dto;

                        var responseRaw = await tivanoBrandServiceClient.ValidateOrderConstraintsAsync(oc);

                        var processor = new ValidateOrderConstraintsReponseProcessor(responseRaw, logger);
                        processor.Process();

                        return processor.Result;
                    },
                    null,
                    null
                );
        }

        [HttpGet("[action]")]
        public AvailabilityCombinationsResponse GetCombinationsStatic()
        {
            return StaticResourcesShim.ReadRulesFromStaticJson();
        }

    }
}
