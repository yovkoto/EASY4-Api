namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]/[action]")]
    [AuthorizeRoles(Roles.PortalAdministrator)]
    public class GroupMembershipController : EasyBaseController
    {
        private IGroupMembershipService groupMembershipService;
        private IUserService userService;

        public GroupMembershipController(IGroupMembershipService groupMembershipService, IUserService userService)
        {
            this.groupMembershipService = groupMembershipService;
            this.userService = userService;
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
        public async Task<IActionResult> GetGroup(int id) => this.Ok(new GroupMembersDTO((await this.groupMembershipService.GetByGroup(id)).Select(x => x.Void)));

        [HttpPost]
        public async Task<IActionResult> Add(GroupMembershipDTO groupMembership)
        {
            if (groupMembership == null)
            {
                return this.BadRequest();
            }

            var existing = await this.userService.GetByVoid(groupMembership.Void);

            if (existing.Count() == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
            }

            return this.Ok(await this.groupMembershipService.Add(groupMembership));
        }

        [HttpPost]
        [Route("~/[controller]/{id}")]
        public async Task<IActionResult> RemoveById(int id)
        {
            await this.groupMembershipService.RemoveByKey(id);
            return this.Ok();
        }

        [HttpPost]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Temo.Dealer, Roles.Temo.BackOffice, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> Filter(GroupMembershipFilterCriteria model)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
                {
                    return await this.groupMembershipService.Filter(model);
                },
                null, null);
        }
    }
}
