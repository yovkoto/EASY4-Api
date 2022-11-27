namespace Light.Easy.Web.Am.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess.Filter;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.Am.Domain.Models;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("[controller]/[action]")]
    [Authorize(Roles = Roles.PortalAdministrator)]
    public class AccountController : EasyBaseController
    {
        private readonly ILogger<AccountController> logger;

        private readonly IAccountService accountService;
        private readonly IUserService userService;

        public AccountController(
            ILogger<AccountController> logger,
            IAccountService accountService,
            IUserService userService) //: base(brandService)
        {
            this.logger = logger;
            this.accountService = accountService;
            this.userService = userService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> CheckRms(string id)
        {
            return await EasyWrapper<AccountRmsResponse>.RunAutoAsync<AccountRmsResponse, object>(async () =>
            {
                return await this.accountService.CheckRms(id);
            },
            null, null);
        }

        [HttpPost]
        public async Task<IActionResult> Filter([FromBody] AccountFilterCriteria model)
        {
            return await EasyWrapper<AccountDTO>.RunAutoAsync<AccountDTO, object>(async () =>
            {
                return null;
                //return this.accountService.CheckRms(id).Result;
            },
            null, null);
        }

        [HttpGet("{key}")]
        public async Task<IActionResult> Get(string key)
        {
            return await EasyWrapper<AccountDTO>.RunAutoAsync<AccountDTO, object>(async () =>
            {
                return await this.accountService.GetByKey(key);
            },
            null, null);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await EasyWrapper<List<AccountDTO>>.RunAutoAsync<List<AccountDTO>, object>(async () =>
            {
                return (await this.accountService.Get()).ToList();
            },
            null, null);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AccountDTO model)
        {
            if (!this.userService.IsAllowedToAddAccounts(this.User as EasyPrincipal, model.Void))
            {
                return Forbid();
            }

            return await EasyWrapper<AccountDTO>.RunAutoAsync<AccountDTO, object>(async () =>
            {
                return await this.accountService.Add(model);
            },
            null, null);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] AccountDTO model)
        {
            await this.accountService.Update(model);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] AccountDTO model)
        {
            await this.accountService.Remove(model);
            return Ok();
        }

        [HttpDelete("{key}")]
        public async Task<IActionResult> Delete(string key)
        {
            await this.accountService.RemoveByKey(key);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Dealer(string id)
        {
            return await EasyWrapper<DealerDTO>.RunAutoAsync<DealerDTO, object>(async () =>
            {
                return (await this.accountService.GetDealer(id));
            },
            null, null);
        }
    }
}
