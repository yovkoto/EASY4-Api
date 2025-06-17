namespace Light.Easy.Scim.Web.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Scim.BusinessLogic.Clients;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Mvc;
    using static Light.Easy.Domain.Common.Constants;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class ScimController : Controller
    {
        private IBrandContainerService brandService;
        private readonly ILogger<ScimController> logger;

        public ScimController(IBrandContainerService brandService, ILogger<ScimController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Confirm([FromBody] OperationContextTyped<OrderConfirmDTO> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);

            logger.LogInformation($"Booking (step activate) by: {context.Principal.Identity.Name}");

            var response = await ((SampleExternalServiceClient)this.brandService).ConfirmAsync(context.Unwrap(HttpContext));

            if (response.Error != null)
            {
                logger.LogError($"Error - {response.Error.Message}");

                if (int.TryParse(response.Error.ErrorCode, out int statusCode))
                {
                    return StatusCode(statusCode, response.Error.Item);
                }

                return StatusCode(500, "An unexpected error occurred.");
            }

            return Ok(response);
        }
    }
}
