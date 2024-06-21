namespace Light.Easy.Ds.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Booking.Domain.Filter;
    using Light.Easy.Domain.Web.Mvc;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    public class BookingController : EasyBaseController
    {
        private readonly IBus bus;

        public BookingController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPost("~/booking/archive/filter")]
        [AllowAnonymous]
        public async Task<IActionResult> ArchiveFilter(DigitalSignArchiveFilterCriteria model)
        {
            var client = this.bus.CreateRequestClient<DigitalSignArchiveFilterCriteria>();
            var req = client.Create(model);
            var response = await req.GetResponse<DigitalSignArchiveResponse>();

            return this.Ok(response.Message);
        }

        [HttpGet("~/booking/archive/get")]
        [AllowAnonymous]
        public async Task<IActionResult> Get()
        {
            var client = this.bus.CreateRequestClient<DigitalSignArchive>();
            var req = client.Create(new DigitalSignArchive());

            var response = await req.GetResponse<DigitalSignArchive>();
            return this.Ok(response.Message);
        }
    }
}
