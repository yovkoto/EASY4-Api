namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;

    [Route("[controller]")]
    [ApiController]
    public class BookingController : ApiController
    {
        private readonly IBookingService bookingService;

        public BookingController(IBookingService bookingService)
        {
            this.bookingService = bookingService;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ProcessDTO> Synchronise(ProcessDTO process)
        {
            var s = await this.GetBodyAsync();
            var p = JsonConvert.DeserializeObject<ProcessDTO>(s);
            return await this.bookingService.Auto(process);
        }
    }
}