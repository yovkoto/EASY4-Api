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
    public class GroupController : EasyBaseController
    {
        private IGroupService groupService;

        public GroupController(IGroupService groupService)
        {
            this.groupService = groupService;
        }

        [HttpPut]
        public async Task<IActionResult> Update(GroupDTO group)
        {
            if (group == null)
            {
                return this.BadRequest();
            }

            await this.groupService.Update(group);

            return this.Ok();
        }


        [HttpGet]
        [Route("~/[controller]")]
        public async Task<IActionResult> Get()
        {
            return this.Ok(await this.groupService.Get());
        }

        [HttpPost]
        public async Task<IActionResult> Add(GroupDTO group)
        {
            if (group == null)
            {
                return this.BadRequest();
            }

            return this.Ok(await this.groupService.Add(group));
        }
    }
}
