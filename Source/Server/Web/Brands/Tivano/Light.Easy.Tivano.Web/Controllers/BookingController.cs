namespace Light.Easy.Tivano.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Fibre.BusinessLogic.Clients;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Tivano.BusinessLogic;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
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
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            this.logger.LogInformation($"booking(step print) by: {context.Principal.Identity.Name}");

            var response = await ((Fibre.BusinessLogic.Clients.TivanoBrandServiceClient)this.brandService).InitiateAsync(context.Unwrap(this.HttpContext));

            if (response.Error != null)
            {
                // usually the code is (int) HttpStatusCode.NotAcceptable
                if (response.Error.ErrorCode == ErrorCodes.Internal.ApiError)
                {
                    return this.StatusCode(404, response.Error);
                }

                return this.StatusCode(int.Parse(response.Error.ErrorCode), response.Error.Item);
            }

            return this.Ok(response);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Confirm(OperationContextTyped<OrderConfirmDTO> context)
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            this.logger.LogInformation($"booking(step activate) by: {context.Principal.Identity.Name}");
            var response = await ((TivanoBrandServiceClient)this.brandService).ConfirmAsync(context.Unwrap(this.HttpContext));

            if (response.Error != null)
            {
                return this.StatusCode(int.Parse(response.Error.ErrorCode), response.Error.Item);
            }

            return this.Ok(response);
        }
    }
}
