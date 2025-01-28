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
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]/[action]")]
    //[Authorize(Policy = Policies.Authenticated)]
    [AuthorizeRoles(Roles.PortalAdministrator)]
    public class MessageController : EasyBaseController
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            this._messageService = messageService;
        }

        [HttpPost]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Temo.Dealer, Roles.Temo.BackOffice, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> Filter(MessageFilterCriteria model)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
                {
                    return await this._messageService.Filter(model);
                },
                null, null);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MessageDTO message)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    await this._messageService.Update(message);
                    return new VoidResponseDTO();
                },
                null, null);
        }

        [HttpPost]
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
                    await this._messageService.Add(message);
                    return new VoidResponseDTO();
                },
                null, null);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(MessageDTO message)
        {
            if (message == null)
            {
                return this.BadRequest();
            }

            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    await this._messageService.Remove(message);
                    return new VoidResponseDTO();
                },
                null, null);
        }
    }
}
