namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using Light.Easy.Cable.Web.Messaging.Messages;

    [ApiController]
    [Route("[controller]")]
    public class BookingController : Controller
    {
        private readonly ICableService brandService;
        private readonly ILogger logger;
        private readonly IBus bus;

        public BookingController(ICableService brandService, ILogger<BookingController> logger, IBus bus)
        {
            this.brandService = brandService;
            this.logger = logger;
            this.bus = bus;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate([FromBody] OperationContextTyped<ProcessDTO> context)
        {
            var client = this.bus.CreateRequestClient<IOrderStartRequestMessage>();
            using var request = client.Create(new
            {
                CorrelationId = context.Id,
                OperationContext = context
            });

            var response = await request.GetResponse<IOrderStartResponseMessage>();

            return Ok(response.Message);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Confirm(OperationContextTyped<ProcessConfirmDTO> context)
        {
            return await EasyWrapper<ContractDTO>.RunAutoAsync(async () =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                this.logger.LogInformation($"confirm by: {context.Principal.Identity.Name}");

                return await this.brandService.ConfirmAsync(context.Unwrap());
            },
            context,
            null);
        }
    }
}
