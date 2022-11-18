namespace Light.Easy.Web.Am.Api.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Microsoft.AspNetCore.Http;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain.Models;
    using Light.Easy.Web.AM.DataAccess.Filter;

    [Route("[controller]")]
    public class AccountController : EasyBaseController
    {
        private readonly ILogger<AccountController> logger;

        private readonly IAccountService accountService;

        public AccountController(
            ILogger<AccountController> logger,
            IAccountService accountService) //: base(brandService)
        {
            this.logger = logger;
            this.accountService = accountService;
        }

        [HttpGet]
        [Route("checkrms/{id}")]
        public async Task<IActionResult> CheckRms(string id)
        {
            return await EasyWrapper<AccountRmsResponse>.RunAuto<AccountRmsResponse, object>(() =>
            {
                return this.accountService.CheckRms(id).Result;
            },
            null, null);
        }

        [HttpPost]
        [Route("filter")]
        public async Task<IActionResult> Filter([FromBody] AccountFilterCriteria model)
        {
            return await EasyWrapper<AccountDTO>.RunAuto<AccountDTO, object>(() =>
            {
                return null;
                //return this.accountService.CheckRms(id).Result;
            },
            null, null);
        }
    }
}
