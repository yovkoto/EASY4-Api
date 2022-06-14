namespace Light.Easy.Web.Log.Controllers
{
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class LogController : ControllerBase
    {
        private readonly ILogJournalService logJournalService;
        private readonly ILogWebRequestRepository logWebRequestService;

        public LogController(ILogJournalService logJournalService, ILogWebRequestRepository logWebRequestService)
        {
            this.logJournalService = logJournalService;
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
            try
            {
                await this.logJournalService.Add(MappingProfile.MapperInstance.Map<LogJournal>(request));
            }
            catch (Exception e)
            {
                System.Diagnostics.Trace.WriteLine(e);
            }

            return Ok();
        }

    }
}
