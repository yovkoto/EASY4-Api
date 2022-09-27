namespace Light.Easy.Tivano.Web.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Tivano.BusinessLogic;
    using Microsoft.AspNetCore.Mvc;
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
            return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, OperationContextTyped<ProcessDTO>>(async () =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                //this.logger.LogInformation($"booking by: {context.Principal.Identity.Name}");

                return await ((TivanoBrandService)this.brandService).InitiateAsync(context.Unwrap(HttpContext));
            },
            context,
            null);
        }
    }
}
