namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Web.Store.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class AvailabilityController : ApiController
    {
        private readonly IBus bus;

        public AvailabilityController(IBus bus)
        {
            this.bus = bus;
        }

        [AllowAnonymous] // TODO SECURE IT
        [HttpGet("{brand}")]
        public async Task<string> GetAvailability(string brand, string city, string zip, string street, string callbackUrl)
        {
            await this.bus.Publish<IAvailabilityRequest>(new { Brand = brand, CallbackUrl = callbackUrl, City = city, Zip = zip, Street = street });
            return "ok";
        }
    }
}