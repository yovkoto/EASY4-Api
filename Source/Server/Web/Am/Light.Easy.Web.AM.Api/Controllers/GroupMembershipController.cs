namespace Light.Easy.Web.AM.Api.Controllers
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.DTO;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]/[action]")]
    [AuthorizeRoles(Roles.PortalAdministrator)]
    public class GroupMembershipController : EasyBaseController
    {
        private IGroupMembershipService groupMembershipService;

        public GroupMembershipController(IGroupMembershipService groupMembershipService)
        {
            this.groupMembershipService = groupMembershipService;
        }

        [HttpPut]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Update(GroupMembershipDTO group)
        {
            if (group == null)
            {
                return this.BadRequest();
            }

            await this.groupMembershipService.Update(group);

            return this.Ok();
        }

        [HttpGet]
        [Route("~/[controller]")]
        public async Task<IActionResult> Get() => this.Ok(await this.groupMembershipService.Get());

        [HttpGet]
        [Route("~/[controller]/{id}")]
        public async Task<IActionResult> GetGroup(Guid id) => this.Ok(new GroupMembersDTO((await this.groupMembershipService.GetByGroup(id)).Select(x => x.Void)));

        [HttpPost]
        public async Task<IActionResult> Add(GroupMembershipDTO groupMembership)
        {
            if (groupMembership == null)
            {
                return this.BadRequest();
            }

            return this.Ok(await this.groupMembershipService.Add(groupMembership));
        }
    }
}
