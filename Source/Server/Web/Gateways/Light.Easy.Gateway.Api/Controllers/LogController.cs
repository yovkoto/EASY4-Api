namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Shared.Models;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class LogController : ControllerBase
    {
        private readonly IBus bus;

        public LogController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPost]
        public async Task<IActionResult> LogWebRequest(LogWebRequest request)
        {
            await this.bus.Publish<LogWebRequest>(request);
            return this.Ok();
        }
    }
}
