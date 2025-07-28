namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class MessageController : EasyBaseController
    {
        private readonly IMessageService messageService;

        public MessageController(IMessageService messageService)
        {
            this.messageService = messageService;
        }

        [HttpPost]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Temo.Dealer, Roles.Temo.BackOffice, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> Filter(MessageFilterCriteria model)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
                {
                    return await this.messageService.Filter(model);
                },
                null, null);
        }

        [HttpPut]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Update(MessageDTO message)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    await this.messageService.Update(message);
                    return new VoidResponseDTO();
                },
                null, null);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] bool isUpToDate = true)
        {
            var messages = await this.messageService.Get();

            if (isUpToDate)
            {
                messages = messages.Where(x => x.ValidTo >= DateTime.UtcNow).ToList();
            }

            return this.Ok(messages);
        }

        [HttpPost]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Add(MessageDTO message)
        {
            if (message == null)
            {
                return this.BadRequest();
            }

            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    message.CreatedBy = this.User.Identity.Name;
                    await this.messageService.Add(message);
                    return new VoidResponseDTO();
                },
                null, null);
        }

        [HttpDelete]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Delete(MessageDTO message)
        {
            if (message == null)
            {
                return this.BadRequest();
            }

            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    await this.messageService.Remove(message);
                    return new VoidResponseDTO();
                },
                null, null);
        }
    }
}
