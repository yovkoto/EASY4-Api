namespace Light.Easy.Web.Log.Controllers
{
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class LogController : ControllerBase
    {
        private readonly ILogJournalService logJournalService;
        private readonly ILogWebRequestService logWebRequestService;

        public LogController(ILogJournalService logJournalService, ILogWebRequestService logWebRequestService)
        {
            this.logJournalService = logJournalService;
            this.logWebRequestService = logWebRequestService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> LogWebRequest(LogWebRequest request)
        {
            this.logWebRequestService.Add(request);

            return Ok();
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> LogJournal(JournalBusRequest request)
        {
            this.logJournalService.Add(MappingProfile.MapperInstance.Map<LogJournal>(request));

            return Ok();
        }

    }
}
