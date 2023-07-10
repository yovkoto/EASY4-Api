namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    [Route("[controller]")]
    [ApiController]
    public class BookingController : ApiController
    {
        private readonly IBookingService bookingService;
        private readonly ILogger logger;

        public BookingController(IBookingService bookingService, ILogger<BookingController> logger)
        {
            this.bookingService = bookingService;
            this.logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Synchronise([FromBody] OperationContextTyped<ProcessDTO> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAutoAsync<ProcessDTO, OperationContextTyped<ProcessDTO>>(async () =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                this.logger.LogInformation($"synchronise booking by: {context.Principal.Identity.Name}");

                return await this.bookingService.Auto(context.model);
            },
            context,
            null);
        }
    }
}