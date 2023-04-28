namespace Light.Easy.Web.Log.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain.Filter;
    using Light.Easy.Web.Log.Domain.Models;
    using Light.Easy.Web.Log.Hubs;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class MonitoringController : ControllerBase
    {
        private readonly IHubContext<MonitoringHub, IMonitoringHub> hubContext;
        private readonly IMonitoringService monitoringService;

        public MonitoringController(IHubContext<MonitoringHub, IMonitoringHub> hubContext, IMonitoringService monitoringService)
        {
            this.hubContext = hubContext;
            this.monitoringService = monitoringService;
        }

        [HttpPost("[action]")]
        [AllowAnonymous]
        public async Task<IActionResult> Log(MonitoringModel model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.monitoringService.Log(model);
                await this.hubContext.Clients.All.MonitoringEntityLogged(model);
                return new VoidResponseDTO();
            }, null, null);
        }

        [HttpPost("[action]")]
        [AllowAnonymous]
        public async Task<IActionResult> Logs(MonitoringLogsFilterCriteria model)
        {
            return await EasyWrapper<FilterResponse>.RunAutoAsync<FilterResponse, object>(async () =>
            {
                return await this.monitoringService.GetLogs(model);
            },
            null, null);
        }
    }
}
