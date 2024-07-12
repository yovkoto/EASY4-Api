namespace Light.Easy.Web.AM.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.DTO;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]/[action]")]
    [AuthorizeRoles(Roles.PortalAdministrator)]
    public class MessageStatusController : EasyBaseController
    {
        private IMessageStatusService messageStatusService;

        public MessageStatusController(IMessageStatusService messageStatusService)
        {
            this.messageStatusService = messageStatusService;
        }

        [HttpPut]
        public async Task<IActionResult> Update(MessageStatusDTO messageStatus)
        {
            if (messageStatus == null)
            {
                return this.BadRequest();
            }

            await this.messageStatusService.Update(messageStatus);

            return this.Ok();
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return this.Ok(await this.messageStatusService.Get());
        }

        [HttpPost]
        public async Task<IActionResult> Add(MessageStatusDTO messageStatus)
        {
            if (messageStatus == null)
            {
                return this.BadRequest();
            }

            return this.Ok(await this.messageStatusService.Add(messageStatus));
        }
    }
}
