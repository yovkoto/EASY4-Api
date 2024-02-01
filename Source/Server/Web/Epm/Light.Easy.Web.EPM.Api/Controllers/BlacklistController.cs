// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Light.Easy.Web.EPM.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.EPM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Linq;
    using Light.Easy.Web.EPM.Domain.Filter;
    using Microsoft.AspNetCore.Http;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BlacklistController : EasyBaseController
    {
        private readonly IBlacklistService blacklistService;

        public BlacklistController(IBlacklistService blacklistService)
        {
            this.blacklistService = blacklistService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetBlackListedResults()
        {
            var blacklisted = await this.blacklistService.Get();

            return this.Ok(blacklisted);
        }

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var data = (await this.blacklistService.Get()).Select(x => MappingProfile.MapperInstance.Map<BlacklistDTO>(x).BrandId.Distinct()).ToList();
            return this.Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BlacklistDTO model)
        {
            var blacklist = MappingProfile.MapperInstance.Map<Blacklist>(model);

            blacklist = await this.blacklistService.Add(blacklist);

            return this.StatusCode(StatusCodes.Status201Created, blacklist.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(BlacklistDTO model)
        {
            await this.blacklistService.Update(MappingProfile.MapperInstance.Map<Blacklist>(model));

            return this.Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await this.blacklistService.RemoveByKey(id);

            return this.Ok();
        }

        [HttpPost("[action]")]
        [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> Filter(BlacklistFilterCriteria model)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
                {
                    return await this.blacklistService.LinqFilter(model);
                },
                null, null);
        }
    }
}
