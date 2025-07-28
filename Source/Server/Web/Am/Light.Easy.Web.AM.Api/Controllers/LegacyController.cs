namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("[controller]/[action]")]
    public class LegacyController : EasyBaseController
    {
        private readonly ILogger<LegacyController> logger;
        private readonly IUserService userService;
        private readonly IAccountService accountService;

        public LegacyController(
            ILogger<LegacyController> logger,
            IUserService userService,
            IAccountService accountService)
        {
            this.logger = logger;
            this.userService = userService;
            this.accountService = accountService;
        }

        [HttpGet]
        public async Task<IActionResult> Support()
        {
            return await EasyWrapper<LegacySupportModel>.RunAutoAsync<LegacySupportModel, object>(
                async () =>
            {
                LegacySupportModel res = new LegacySupportModel();

                res.Users = MappingProfile.MapperInstance.Map<IEnumerable<UserDTO>, IEnumerable<UserSimpleDTO>>(await this.userService.GetByType((int)EUserType.vodafone));

                res.Positions = await this.userService.GetPositions();

                res.Salutations = await this.userService.GetSalutations();

                res.Roles = (await this.userService.GetRoles(ERoleRight.editable)).Select(x => new Easy.Domain.Shared.Models.ListBaseDescFlag<string>()
                {
                    Id = x.Name,
                    Flag = x.Flag,
                    Name = x.Description,
                    Description = x.Description
                });

                res.Statuses = await this.userService.GetStatuses();

                res.UserTypes = await this.userService.GetUserTypes();

                res.Regions = await this.userService.GetRegions();

                return res;
            },
                null, null);
        }

        [HttpGet]
        public async Task<IActionResult> Structures()
        {
            return await EasyWrapper<LegacySupportModel>.RunAutoAsync<LegacySupportModel, object>(
                async () =>
            {
                LegacySupportModel res = new LegacySupportModel();

                res.Positions = await this.userService.GetPositions();

                res.Salutations = await this.userService.GetSalutations();

                res.Roles = (await this.userService.GetRoles(ERoleRight.editable)).Select(x => new Easy.Domain.Shared.Models.ListBaseDescFlag<string>()
                {
                    Id = x.Name,
                    Flag = x.Flag,
                    Name = x.Description,
                    Description = x.Description
                });

                res.Statuses = await this.userService.GetStatuses();

                res.UserTypes = await this.userService.GetUserTypes();

                res.Regions = await this.userService.GetRegions();

                return res;
            },
                null, null);
        }
    }
}
