namespace Light.Easy.Web.Log.Controllers
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain.Models;
    using Light.Easy.Web.Log.Hubs;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class EmailNotificationController : EasyBaseController
    {
        private readonly IHubContext<EmailNotificationHub, IEmailNotificationHub> hubContext;
        private readonly IBus bus;
        private readonly IEmailNotificationService service;

        public EmailNotificationController(
            IHubContext<EmailNotificationHub,
            IEmailNotificationHub> hubContext,
            IBus bus,
            IEmailNotificationService service)
        {
            this.hubContext = hubContext;
            this.bus = bus;
            this.service = service;
        }

        [HttpGet("[action]")]
        [AllowAnonymous]
        //[Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> StartReminder()
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    await this.service.SendEmailReminders();

                    return new VoidResponseDTO();
                }, null, null);
        }

        [HttpPost("[action]")]
        [AllowAnonymous]
        //[Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Log(EmailNotificationModel model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    await this.bus.Publish(model);

                    await this.hubContext.Clients.All.EmailNotificationEntityLogged(model);

                    return new VoidResponseDTO();
                }, null, null);
        }
    }
}
