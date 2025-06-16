namespace Light.Easy.Fibre.Web.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Fibre.BusinessLogic.Clients;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [Route("[controller]")]
    public class BookingController : Controller
    {
        private IBrandContainerService brandService;
        private readonly ILogger<BookingController> logger;

        public BookingController(IBrandContainerService brandService, ILogger<BookingController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate([FromBody] OperationContextTyped<OrderInitiateDTO> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);

            logger.LogInformation($"Booking initiated by: {context.Principal.Identity.Name}");

            var response = await ((TivanoBrandServiceClient)this.brandService).InitiateAsync(context.Unwrap(HttpContext));

            if (response.Error is { ErrorCode: ErrorCodes.Internal.ApiError })
            {
                logger.LogError($"Error - {response.Error.Message}");
                return NotFound(response.Error);
            }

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

        [HttpPost("[action]")]
        public async Task<IActionResult> Confirm([FromBody] OperationContextTyped<OrderConfirmDTO> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);

            logger.LogInformation($"Booking (step activate) by: {context.Principal.Identity.Name}");

            var response = await ((TivanoBrandServiceClient)this.brandService).ConfirmAsync(context.Unwrap(HttpContext));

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
