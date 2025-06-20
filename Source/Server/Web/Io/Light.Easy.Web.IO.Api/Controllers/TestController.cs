namespace Light.Easy.Web.IO.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Web.IO.Domain.Messages;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IBus bus;

        public TestController(IBus bus)
        {
            this.bus = bus;
        }

        // TODO: kp: remove this testung -> Whole controller
        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<ActionResult> Sms()
        {
            await this.bus.Publish<ISmsRequest>(new { Receiver = "359892024111", Text = "Test sms to Kyci phone. ä, ö, ü" });

            return this.Ok();
        }
    }
}