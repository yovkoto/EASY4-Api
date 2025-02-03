namespace Light.Easy.Tivano.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Fibre.BusinessLogic.Clients;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Tivano.BusinessLogic;
    using Light.Easy.Tivano.Domain.Response;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    public class AvailabilityController : Controller
    {
        private readonly IBrandContainerService brandService;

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
                var res = await ((TivanoBrandServiceClient)this.brandService).GetAvailabilityAsync(context.Unwrap(this.HttpContext));
                return res;
            },
                null, null);
        }
    }
}
