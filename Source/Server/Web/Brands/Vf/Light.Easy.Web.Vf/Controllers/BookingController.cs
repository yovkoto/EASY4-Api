namespace Light.Easy.Web.Vf.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BookingController : ApiController
    {
        private readonly IBrandContainerService brandService;
        private readonly ILogger<BookingController> logger;

        public BookingController(
            IBrandContainerService brandService,
            ILogger<BookingController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate(OperationContextTyped<OrderInitiateDTO> context)
        {
            return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, OperationContextTyped<OrderInitiateDTO>>(
                async () =>
                {
                    context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                    this.logger.LogInformation($"booking by : {context.Principal.Identity.Name}");

                    return await this.brandService.InitiateAsync(context.Unwrap());
                },
                null,
                null);
        }
    }
}
