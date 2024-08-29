namespace Light.Easy.Web.Am.Api.Controllers
{
    using Easy.Domain.Common.Enums;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Cache.Domain;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.Domain.Filter;
    using Light.Easy.Web.Am.Domain.Models;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]/[action]")]
    public class AccountController : EasyBaseController
    {
        private readonly ILogger<AccountController> logger;
        private readonly IAccountService accountService;
        private readonly IUserService userService;
        private readonly IDealerCache dealerCache;

        public AccountController(
            ILogger<AccountController> logger,
            IAccountService accountService,
            IUserService userService,
            IDealerCache dealerCache)
            : base()
        {
            this.logger = logger;
            this.accountService = accountService;
            this.userService = userService;
            this.dealerCache = dealerCache;
        }

        [HttpGet("{id}")]
        // [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator, Roles.Temo.Callcenter, Roles.Temo.Dealer)]
        [Authorize(Policy = Policies.AlowedClientApps)]
        public async Task<IActionResult> CheckRms(string id)
        {
            return await EasyWrapper<AccountRmsResponse>.RunAutoAsync<AccountRmsResponse, object>(
                async () =>
            {
                return await this.accountService.CheckRms(id);
            },
                null, null);
        }

        [HttpGet("~/[controller]/{void}")]
        [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator)]
        public async Task<IActionResult> Get(string @void, [FromQuery] string options = null)
        {
            return await EasyWrapper<AccountDTO>.RunAutoAsync<AccountDTO, object>(
                async () =>
            {
                var easyUser = EasyPrincipal.FromContext(this.HttpContext);

                this.logger.LogInformation($"Try get account: {@void}");

                var a = await this.accountService.GetByKey(@void);

                // dummy param
                if (options != null)
                {
                    a.Parents = await this.accountService.GetParents(@void);
                }

                // 2023-11-21 sm - stupid fix
                // 2024-04-13 sm - still needed :)
                if (easyUser.FraudRules != Easy.Domain.Common.Enums.EFraudRules.Undefiend)
                {
                    a.Properties.FraudRules = (int)easyUser.FraudRules;
                }

                a.VAccountBooking = await this.accountService.GetAccountBookInfo(@void);

                return a;
            },
                null, null);
        }

        [HttpGet]
        public async Task<IActionResult> Hierarchy()
        {
            return await EasyWrapper<EasyList<AccountHierarchy>>.RunAutoAsync<EasyList<AccountHierarchy>, object>(
                async () =>
                {
                    var accounts = await this.accountService.GetAccountHierarchy();

                    return new EasyList<AccountHierarchy>(accounts);
                },
                null, null);
        }

        [HttpGet]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Get()
        {
            var accounts = await this.accountService.Get();
            return this.Ok(accounts);
        }

        /// <summary>
        /// 2023-03-30 sm - used in bo.viewusers in account, e3.ui list dealer users
        /// </summary>
        /// <param name="void"></param>
        /// <returns></returns>
        /// <exception cref="EasyException"></exception>
        [HttpGet]
        [Route("~/[controller]/{void}/users")]
        [AuthorizeRoles(Roles.UserManager, Roles.ShopManager, Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Nl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> GetUsers(string @void)
        {
            return await EasyWrapper<EasyList<UserDTO>>.RunAutoAsync<EasyList<UserDTO>, object>(
                async () =>
            {
                var easyUser = EasyPrincipal.FromContext(this.HttpContext);

                if (@void != easyUser.VoId && easyUser.InAnyRole(Roles.UserManager, Roles.ShopManager))
                {
                    throw new EasyException(ErrorCodes.Security.VoidAccessError);
                }

                return new EasyList<UserDTO>(await this.userService.GetByVoid(@void));
            },
                null, null);
        }

        [HttpPost]
        [Authorize(Policy = Policies.Authenticated)]
        public async Task<IActionResult> Add([FromBody] AccountDTO model)
        {
            return await EasyWrapper<AccountDTO>.RunAutoAsync<AccountDTO, object>(
                async () =>
            {
                if (!this.userService.IsAllowedToAddAccounts(EasyPrincipal.FromClaims(this.User)))
                {
                    throw new EasyException(ErrorCodes.Container.Am.AddAccountForbidden);
                }

                return await this.accountService.Add(model);
            },
                null, null);
        }

        [HttpPost]
        [Authorize(Policy = Policies.Authenticated)]
        public async Task<IActionResult> AddUsers([FromBody] IEnumerable<AccountDTO> models)
        {
            return await EasyWrapper<EasyList<AccountDTO>>.RunAutoAsync<EasyList<AccountDTO>, object>(
                async () =>
                {
                    if (!this.userService.IsAllowedToAddAccounts(EasyPrincipal.FromClaims(this.User)))
                    {
                        throw new EasyException(ErrorCodes.Container.Am.AddAccountForbidden);
                    }

                    return new EasyList<AccountDTO>(await this.accountService.AddRange(models));
                },
                null, null);
        }

        [HttpPut]
        [Authorize(Policy = Policies.Authenticated)]
        public async Task<IActionResult> Update([FromBody] AccountDTO model)
        {
            model.Properties.ChangedByUsername = this.User.Identity.Name;

            await this.accountService.Update(model);
            return this.Ok();
        }

        [HttpDelete]
        [Authorize(Policy = Policies.Authenticated)]
        public async Task<IActionResult> Delete([FromBody] AccountDTO model)
        {
            await this.accountService.Remove(model);
            return this.Ok();
        }

        [HttpDelete("{key}")]
        [Authorize(Policy = Policies.Authenticated)]
        public async Task<IActionResult> Delete(string key)
        {
            await this.accountService.RemoveByKey(key);
            return this.Ok();
        }

        [HttpGet("{id}")]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Hl)]
        public async Task<IActionResult> Am(string id)
        {
            return await EasyWrapper<AccountDTO>.RunAutoAsync<AccountDTO, object>(
                async () =>
            {
                return await this.accountService.GetByKey(id);
            },
                null, null);
        }

        [HttpPost]
        [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> Filter(AccountFilterCriteria model)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
            {
                return await this.accountService.Filter(this.User, model);
            },
                null, null);
        }

        [HttpPost("~/[controller]/v2/filter")]
        [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> FilterV2(AccountFilterCriteria model)
        {
            return await EasyWrapper<LinqFilterResponse>.RunAutoAsync<LinqFilterResponse, object>(
                async () =>
            {
                return await this.accountService.LinqFilter(this.User, model);
            },
                null, null);
        }

        [HttpPost("~/[controller]/[action]")]
        [Authorize(Policy = Policies.Authenticated)]
        public async Task<IActionResult> Query(AccountQueryCriteria model)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
            {
                var accountQueryCriteria = new AccountQueryCriteria
                {
                    Paging = new Pagination
                    {
                        Start = 0,
                        PageSize = int.MaxValue
                    },

                    Query = new List<Query>
                    {
                        new Query
                        {
                            // todo: (2024-02-01) sm tbd with tg
                            Field = "FraudRules",
                            Operator = EQueryOperator.equal,
                            // 2024-08-29 sm: replacement for BOUsers
                            Value = (int)EFraudRules.NoPass + (int)EFraudRules.TanExternal
                        }
                    }
                };

                return await this.accountService.Query(this.User, accountQueryCriteria);
            },
                null, null);
        }

        [HttpPatch]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Nl, Roles.Positions.Bo, Roles.Positions.Hl)]
        [Route("~/[controller]/{void}/status/{status}")]
        public async Task<IActionResult> Status(string @void, string status)
        {
            return await EasyWrapper<AccountStatusDTO>.RunAutoAsync<AccountStatusDTO, object>(
                async () =>
            {
                return await this.accountService.PatchStatus(@void, status);
            },
                null, null);
        }

        [HttpGet]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/[controller]/{void}/properties")]
        public async Task<IActionResult> GetProperties(string @void)
        {
            return await EasyWrapper<AccountPropertiesDTO>.RunAutoAsync<AccountPropertiesDTO, object>(
                async () =>
            {
                return await this.accountService.GetProperties(@void);
            },
                null, null);
        }

        [HttpPatch]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/[controller]/{void}/apply")]
        public async Task<IActionResult> Apply(string @void, [FromBody] PropertyMapperModel model)
        {
            return await EasyWrapper<AccountDTO>.RunAutoAsync<AccountDTO, object>(
                async () =>
            {
                model.Id = @void;
                return await this.accountService.ApplyProperties(model);
            },
                null, null);
        }

        [HttpPatch]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.VB.BA)]
        [Route("~/[controller]/{void}/properties")]
        public async Task<IActionResult> PatchProperties(string @void, [FromBody] AccountPropertiesDTO model)
        {
            return await EasyWrapper<AccountPropertiesDTO>.RunAutoAsync<AccountPropertiesDTO, object>(
                async () =>
            {
                if (model.Id == null)
                {
                    model.Id = @void;
                }

                model.ChangedByUsername = this.User.Identity.Name;

                return await this.accountService.PatchProperties(@void, model);
            },
                null, null);
        }

        [HttpPatch]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/[controller]/{void}/epos")]
        public async Task<IActionResult> PatchEpos(string @void, [FromBody] AccountEposDTO model)
        {
            return await EasyWrapper<AccountEposDTO>.RunAutoAsync<AccountEposDTO, object>(
                async () =>
            {
                if (model.Id == null)
                {
                    model.Id = @void;
                }

                return await this.accountService.PatchEpos(model);
            },
                null, null);
        }

        [HttpPut]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/[controller]/{void}/epos")]
        public async Task<IActionResult> PutEpos(string @void, [FromBody] AccountEposDTO model)
        {
            return await EasyWrapper<AccountEposDTO>.RunAutoAsync<AccountEposDTO, object>(
                async () =>
            {
                if (model.Id == null)
                {
                    model.Id = @void;
                }

                return await this.accountService.PutEpos(model);
            },
                null, null);
        }

        [HttpPut]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/[controller]/{void}/properties")]
        public async Task<IActionResult> PutProperties(string @void, [FromBody] AccountPropertiesDTO model)
        {
            return await EasyWrapper<AccountPropertiesDTO>.RunAutoAsync<AccountPropertiesDTO, object>(
                async () =>
            {
                if (model.Id == null)
                {
                    model.Id = @void;
                }

                return await this.accountService.PutProperties(@void, model);
            },
                null, null);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Policies.Authenticated)]
        public async Task<IActionResult> Dealer(string id)
        {
            return await EasyWrapper<DealerDTO>.RunAutoAsync<DealerDTO, object>(
                async () =>
                {
                    return await this.accountService.GetDealer(id);
                },
                null, null);
        }

        [HttpGet]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/[controller]/dealers")]
        public async Task<IEnumerable<Dealer>> GetAllDealers(string id) => await this.accountService.GetAllDealers();

        [HttpGet]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/[controller]/get/dealer/{id}")]
        public async Task<Dealer> GetSingleDealer(string id) => await this.accountService.GetSingleDealer(id);
    }
}
