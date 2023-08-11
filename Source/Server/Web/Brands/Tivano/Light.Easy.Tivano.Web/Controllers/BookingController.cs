namespace Light.Easy.Tivano.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Tivano.BusinessLogic;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    public class BookingController : Controller
    {
        IBrandContainerService brandService;

        public BookingController(IBrandContainerService brandService)
        {
            this.brandService = brandService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate([FromBody] OperationContextTyped<OrderInitiateDTO> context)
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            // this.logger.LogInformation($"booking by: {context.Principal.Identity.Name}");
            var response = await ((TivanoBrandService)this.brandService).InitiateAsync(context.Unwrap(this.HttpContext));

            if (response.Error != null)
            {
                // usually the code is (int) HttpStatusCode.NotAcceptable
                return this.StatusCode(int.Parse(response.Error.ErrorCode), response.Error.Item);
            }

            return this.Ok(response);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Confirm(OperationContextTyped<OrderConfirmDTO> context)
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            // this.logger.LogInformation($"booking by: {context.Principal.Identity.Name}");
            var response = await ((TivanoBrandService)this.brandService).ConfirmAsync(context.Unwrap(this.HttpContext));

            if (response.Error != null)
            {
                return this.StatusCode(int.Parse(response.Error.ErrorCode), response.Error.Item);
            }

            return this.Ok(response);
        }
    }
}
