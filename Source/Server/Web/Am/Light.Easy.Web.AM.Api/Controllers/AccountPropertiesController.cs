namespace Light.Easy.Web.Am.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.Domain.Filter;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Route("account")]
    [Authorize(Policy = Policies.Authenticated)]
    public class AccountPropertiesController : EasyBaseController
    {
        private readonly ILogger<AccountController> logger;
        private readonly IAccountService accountService;
        private readonly IUserService userService;

        public AccountPropertiesController(
            ILogger<AccountController> logger,
            IAccountService accountService,
            IUserService userService)
            : base()
        {
            this.logger = logger;
            this.accountService = accountService;
            this.userService = userService;
        }

        [HttpGet]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.BO.FM)]
        [Route("~/account/properties/{void}")]
        public async Task<bool> GetAccountByVoid(string @void)
        {
            return await this.accountService.GetAccountByVoid(@void);
        }

        [HttpPost]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.BO.FM)]
        public async Task<IActionResult> GetAllAccountProperties(AccountFilterCriteria model)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
                {
                    AccountQueryCriteria accountQueryCriteria = new AccountQueryCriteria()
                    {
                        Paging = new Pagination() { Start = 0, PageSize = int.MaxValue },
                        Query = new List<Query>()
                        {
                            new Query()
                            {
                                Field = "FraudCounter", Operator = Easy.Domain.Common.Enums.EQueryOperator.equal, Value = Defaults.DefaultFraudNumber
                            }
                        }
                    };

                    AccountQueryResponse res = await this.accountService.QueryWhiteListUsers(this.User, accountQueryCriteria);
                    IList<AccountFitLevel> voidLevels = res.TempSet;

                    return await this.accountService.GetAllAccountProperties(model, voidLevels, this.User);
                },
                null, null);
        }

        [HttpPut]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.BO.FM)]
        [Route("~/account/{void}")]
        public async Task<IActionResult> UpdateAccountProperty(string @void)
        {
            return await EasyWrapper<AccountPropertiesDTO>.RunAutoAsync<AccountPropertiesDTO, object>(
                async () =>
                {
                    return await this.accountService.UpdateAccountProperty(@void);
                },
                null, null);
        }

        [HttpPatch]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.BO.FM)]
        [Route("~/account/{id}/properties/tanauth/{value}")]
        public async Task<IActionResult> TanAuth(string id, string value)
        {
            return await EasyWrapper<AccountPropertiesDTO>.RunAutoAsync<AccountPropertiesDTO, object>(
                async () =>
            {
                var m = new PropertyMapperModel()
                {
                    Id = id,
                    Properties = new Dictionary<string, object>()
                    {
                        { "FraudRules", value != null && value == "1" ? 384 : 0 },
                        //{ "TanAuthExCustomer", value != null && value == "1" ? true : false },
                        { "TanAuthDateSet", value != null && value == "1" ? (DateTime?)DateTime.Now : null }
                    }
                };

                return await this.accountService.ApplyPropertiesProperties(m);
            },
                null, null);
        }
    }
}
