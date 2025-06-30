namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    [Authorize(Policy = Policies.Authenticated)]
    [Route("user/substitution/[action]")]
    public class UserSubstitutionController : EasyBaseController
    {
        private readonly ILogger<UserSubstitutionController> logger;
        private readonly IUserSubstitutionService userSubstitutionService;

        public UserSubstitutionController(
            ILogger<UserSubstitutionController> logger,
            IUserSubstitutionService userSubstitutionService)
            : base()
        {
            this.logger = logger;
            this.userSubstitutionService = userSubstitutionService;
        }

        [HttpPost]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl)]
        public async Task<IActionResult> Filter(UserSubFilterCriteria model)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
            {
                return await this.userSubstitutionService.Filter(EasyPrincipal.FromContext(this.HttpContext), model);
            },
                null, null);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] UserSubstitutionDTO model)
        {
            return await EasyWrapper<UserSubstitutionDTO>.RunAutoAsync<UserSubstitutionDTO, object>(
                async () =>
            {
                return await this.userSubstitutionService.Add(model);
            },
                null, null);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UserSubstitutionDTO model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
            {
                await this.userSubstitutionService.Update(model);
                return new VoidResponseDTO();
            },
                null, null);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(Guid id)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
            {
                await this.userSubstitutionService.RemoveByKey(id);
                return new VoidResponseDTO();
            },
                null, null);
        }
    }
}
