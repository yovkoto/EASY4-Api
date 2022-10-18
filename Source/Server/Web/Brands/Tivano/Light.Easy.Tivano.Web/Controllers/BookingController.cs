namespace Light.Easy.Tivano.Web.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Tivano.BusinessLogic;
    using Light.Easy.Tivano.Domain.Response;
    using Microsoft.AspNetCore.Mvc;
    using System.Net;
    using System.Threading.Tasks;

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
        public async Task<IActionResult> Initiate(OperationContextTyped<ProcessDTO> context)
        {
            
            context.Principal = EasyPrincipal.FromContext(HttpContext);

            //this.logger.LogInformation($"booking by: {context.Principal.Identity.Name}");

            var response = await ((TivanoBrandService)this.brandService).InitiateAsync(context.Unwrap(HttpContext));

            if (response.Error != null)
            {
                //usually the code is (int) HttpStatusCode.NotAcceptable
                return StatusCode(int.Parse(response.Error.ErrorCode), response.Error.Item);
            }

            return Ok(response);
        }
    }
}
