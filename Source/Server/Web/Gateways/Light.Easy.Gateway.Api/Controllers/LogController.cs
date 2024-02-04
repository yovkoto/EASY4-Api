namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;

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
