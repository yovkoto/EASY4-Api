namespace Light.Easy.Web.Log.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Filter;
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
        private readonly ILogJournalService journalService;

        public LogController(IBus bus,
            ILogWebRequestRepository logWebRequestService,
            ILogJournalService logJournalService)
        {
            this.bus = bus;
            this.logWebRequestService = logWebRequestService;
            this.journalService = logJournalService;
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
            await this.bus.Publish(request);

            return Ok();
        }

        [HttpPost("journal/[action]")]
        [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> Filter(JournalFilterCriteria model)
        {
            return await EasyWrapper<LinqFilterResponse>.RunAutoAsync<LinqFilterResponse, object>(async () =>
            {
                return await this.journalService.LinqFilter(model);
            },
            null, null);
        }
    }
}
