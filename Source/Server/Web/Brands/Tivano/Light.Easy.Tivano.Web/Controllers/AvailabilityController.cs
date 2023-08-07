namespace Light.Easy.Tivano.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Tivano.BusinessLogic;
    using Light.Easy.Tivano.Domain.Response;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    public class AvailabilityController : Controller
    {
        IBrandContainerService brandService;

        public AvailabilityController(IBrandContainerService brandService)
        {
            this.brandService = brandService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAvailability(OperationContextTyped<Easy.Domain.Shared.Models.Address> context)
        {
            return await EasyWrapper<AvailabilityResponseRaw>.RunAutoAsync<AvailabilityResponseRaw, object>(
                async () =>
            {
                await ((TivanoBrandService)this.brandService).GetAvailabilityAsync(context.Unwrap(this.HttpContext));

                var res = await ((TivanoBrandService)this.brandService).GetAvailabilityAsync(context.Unwrap(this.HttpContext));
                return res;
            },
                null, null);
        }
    }
}
