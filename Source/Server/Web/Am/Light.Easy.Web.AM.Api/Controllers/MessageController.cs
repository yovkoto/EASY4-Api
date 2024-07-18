namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.DTO;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]/[action]")]
    [AuthorizeRoles(Roles.PortalAdministrator)]
    public class MessageController : EasyBaseController
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            this._messageService = messageService;
        }

        [HttpPut]
        public async Task<IActionResult> Update(MessageDTO message)
        {
            if (message == null)
            {
                return this.BadRequest();
            }

            await this._messageService.Update(message);

            return this.Ok();
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return this.Ok(await this._messageService.Get());
        }

        [HttpPost]
        public async Task<IActionResult> Add(MessageDTO message)
        {
            if (message == null)
            {
                return this.BadRequest();
            }

            return this.Ok(await this._messageService.Add(message));
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(MessageDTO message)
        {
            if (message == null)
            {
                return this.BadRequest();
            }

            await this._messageService.Remove(message);

            return this.Ok();
        }
    }
}
