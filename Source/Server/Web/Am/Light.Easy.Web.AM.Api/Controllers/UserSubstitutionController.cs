namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    [Route("user/substitution/[action]")]
    [AllowAnonymous]
    public class UserSubstitutionController : EasyBaseController
    {
        private readonly ILogger<UserSubstitutionController> logger;
        private readonly IUserSubstitutionService userSubstitutionService;

        public UserSubstitutionController(ILogger<UserSubstitutionController> logger,
            IUserSubstitutionService userSubstitutionService) : base()
        {
            this.logger = logger;
            this.userSubstitutionService = userSubstitutionService;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] UserSubstitutionDTO model)
        {
            return await EasyWrapper<UserSubstitutionDTO>.RunAutoAsync<UserSubstitutionDTO, object>(async () =>
            {
                return await this.userSubstitutionService.Add(model);
            },
            null, null);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UserSubstitutionDTO model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.userSubstitutionService.Update(model);
                return new VoidResponseDTO();
            },
            null, null);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(Guid id)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.userSubstitutionService.RemoveByKey(id);
                return new VoidResponseDTO();
            },
            null, null);
        }
    }
}
