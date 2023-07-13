namespace Light.Easy.Web.Log.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
<<<<<<< HEAD
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Services.Mapping;
=======
>>>>>>> ec1d12da262ac914567e276d1a3fdecc1a4217be
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Filter;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
<<<<<<< HEAD
    using System.Collections.Generic;
    using System.Threading.Tasks;
=======
>>>>>>> ec1d12da262ac914567e276d1a3fdecc1a4217be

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
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Filter(JournalFilterCriteria model)
        {
            return await EasyWrapper<LinqFilterResponse>.RunAutoAsync<LinqFilterResponse, object>(async () =>
            {
                return await this.journalService.LinqFilter(model);
            },
            null, null);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetTypes()
        {
            return await EasyWrapper<EasyList<int>>.RunAutoAsync<EasyList<int>, object>(async () =>
            {
                var journalTypes = await this.journalService.GetJournalTypes();

                return new EasyList<int>(journalTypes);

            }, null, null);
        }
    }
}
