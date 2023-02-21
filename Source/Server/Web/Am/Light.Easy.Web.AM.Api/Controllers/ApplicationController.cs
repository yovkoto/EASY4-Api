namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Authorize]
    [Route("[controller]")]
    public class ApplicationController : EasyBaseController
    {
        private readonly ILogger<ApplicationController> logger;
        private readonly IAccessTokenService accessTokenService;
        private readonly IAccessIpService accessIpService;

        public ApplicationController(ILogger<ApplicationController> logger,
            IAccessTokenService accessTokenService,
            IAccessIpService accessIpService)
        {
            this.logger = logger;
            this.accessTokenService = accessTokenService;
            this.accessIpService = accessIpService;
        }

        [HttpPost("accesstoken/[action]")]
        public async Task<IActionResult> Add([FromBody] AccessTokenDTO model)
        {
            return await EasyWrapper<AccessTokenDTO>.RunAutoAsync<AccessTokenDTO, object>(async () =>
            {
                return await this.accessTokenService.Add(model);
            },
            null, null);
        }

        [HttpGet("accesstoken/get/{id}")]
        public async Task<IActionResult> GetAccessTokens(int id)
        {
            return await EasyWrapper<AccessTokenDTO>.RunAutoAsync<AccessTokenDTO, object>(async () =>
            {
                return await this.accessTokenService.GetByKey(id);
            },
            null, null);
        }

        [HttpGet("accesstoken/get")]
        public async Task<IActionResult> GetAccessTokens()
        {
            return await EasyWrapper<EasyList<AccessTokenDTO>>.RunAutoAsync<EasyList<AccessTokenDTO>, object>(async () =>
            {
                var tokens = await this.accessTokenService.Get();
                return new EasyList<AccessTokenDTO>
                {
                    Data = tokens,
                };
            },
            null, null);
        }

        [HttpPut("accesstoken/[action]")]
        public async Task<IActionResult> Update([FromBody] AccessTokenDTO model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.accessTokenService.Update(model);
                return new VoidResponseDTO();
            },
            null, null);
        }

        [HttpDelete("accesstoken/[action]")]
        public async Task<IActionResult> Delete([FromBody] AccessTokenDTO model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.accessTokenService.Remove(model);
                return new VoidResponseDTO();
            },
            null, null);
        }

        [HttpDelete("accesstoken/delete/{id}")]
        public async Task<IActionResult> DeleteAccessToken(int id)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.accessTokenService.RemoveByKey(id);
                return new VoidResponseDTO();
            },
            null, null);
        }


        [HttpPost("accessip/[action]")]
        public async Task<IActionResult> Add([FromBody] AccessIpDTO model)
        {
            return await EasyWrapper<AccessIpDTO>.RunAutoAsync<AccessIpDTO, object>(async () =>
            {
                return await this.accessIpService.Add(model);
            },
            null, null);
        }

        [HttpGet("accessip/get/{id}")]
        public async Task<IActionResult> GetAccessIp(int id)
        {
            return await EasyWrapper<AccessIpDTO>.RunAutoAsync<AccessIpDTO, object>(async () =>
            {
                return await this.accessIpService.GetByKey(id);
            },
            null, null);
        }

        [HttpGet("accessip/get")]
        public async Task<IActionResult> GetAccessIps()
        {
            return await EasyWrapper<EasyList<AccessIpDTO>>.RunAutoAsync<EasyList<AccessIpDTO>, object>(async () =>
            {
                var tokens = await this.accessIpService.Get();
                return new EasyList<AccessIpDTO>
                {
                    Data = tokens,
                };
            },
            null, null);
        }

        [HttpPut("accessip/[action]")]
        public async Task<IActionResult> Update([FromBody] AccessIpDTO model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.accessIpService.Update(model);
                return new VoidResponseDTO();
            },
            null, null);
        }

        [HttpDelete("accessip/[action]")]
        public async Task<IActionResult> Delete([FromBody] AccessIpDTO model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.accessIpService.Remove(model);
                return new VoidResponseDTO();
            },
            null, null);
        }

        [HttpDelete("accessip/delete/{id}")]
        public async Task<IActionResult> DeleteAccessIp(int id)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.accessIpService.RemoveByKey(id);
                return new VoidResponseDTO();
            },
            null, null);
        }
    }
}
