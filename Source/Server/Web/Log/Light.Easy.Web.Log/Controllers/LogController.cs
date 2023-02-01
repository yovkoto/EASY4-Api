namespace Light.Easy.Web.Log.Controllers
{
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class LogController : ControllerBase
    {
        private readonly IBus bus;
        private readonly ILogWebRequestRepository logWebRequestService;

        public LogController(IBus bus, ILogWebRequestRepository logWebRequestService)
        {
            this.bus = bus;
            this.logWebRequestService = logWebRequestService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> LogWebRequest(LogWebRequest request)
        {
            await this.logWebRequestService.Add(request);
            return Ok();
        }

        [HttpPost("[action]")]
        [AllowAnonymous]
        public async Task<IActionResult> Journal(JournalBusRequest request)
        {
            await this.bus.Publish(MappingProfile.MapperInstance.Map<LogJournal>(request));

            return Ok();
        }
    }
}
