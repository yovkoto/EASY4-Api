namespace Light.Easy.Web.Log.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain.Filter;
    using Light.Easy.Web.Log.Domain.Models;
    using Light.Easy.Web.Log.Hubs;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class MonitoringController : EasyBaseController
    {
        private readonly IHubContext<MonitoringHub, IMonitoringHub> hubContext;
        private readonly IMonitoringService monitoringService;
        private readonly IBus bus;

        public MonitoringController(IHubContext<MonitoringHub, IMonitoringHub> hubContext, IMonitoringService monitoringService, IBus bus)
        {
            this.hubContext = hubContext;
            this.monitoringService = monitoringService;
            this.bus = bus;
        }

        [HttpPost("[action]")]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Log(MonitoringModel model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
            {
                await this.bus.Publish<MonitoringModel>(model);

                await this.hubContext.Clients.All.MonitoringEntityLogged(model);

                return new VoidResponseDTO();
            }, null, null);
        }

        [HttpPost("[action]")]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Logs(MonitoringLogsFilterCriteria model)
        {
            return await EasyWrapper<FilterResponse>.RunAutoAsync<FilterResponse, object>(
                async () =>
            {
                return await this.monitoringService.GetLogs(model);
            },
                null, null);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetContainers()
        {
            return await EasyWrapper<EasyList<string>>.RunAutoAsync<EasyList<string>, object>(
                async () =>
                {
                    return new EasyList<string>(await this.monitoringService.GetContainers());
                },
                null, null);
        }

        [HttpPost("~/[controller]/filter")]
        [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> Filter(MonitoringLogsFilterCriteria model)
        {
            return await EasyWrapper<LinqFilterResponse>.RunAutoAsync<LinqFilterResponse, object>(
                async () =>
                {
                    return await this.monitoringService.LinqFilter(model);
                },
                null, null);
        }
    }
}
