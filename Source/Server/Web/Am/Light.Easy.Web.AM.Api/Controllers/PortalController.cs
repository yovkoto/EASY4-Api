namespace Light.Easy.Web.AM.Api.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using Light.Easy.Web.Log.Domain.Filter;
    using MassTransit.Initializers;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class PortalController : EasyBaseController
    {
        private readonly IPortalAccessRulesService portalService;

        public PortalController(IPortalAccessRulesService portalService)
        {
            this.portalService = portalService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> WorkingHours()
        {
            return await EasyWrapper<EasyList<object>>.RunAutoAsync<EasyList<object>, object>(
                async () =>
            {
                var workingHours = await this.portalService.GetWorkingHours();

                return new EasyList<object>(workingHours);
            },
                null,
                null);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> WorkingDays()
        {
            return await EasyWrapper<EasyList<object>>.RunAutoAsync<EasyList<object>, object>(
                async () =>
                {
                    var workingHours = await this.portalService.GetWorkingDays();

                    return new EasyList<object>(workingHours);
                },
                null,
                null);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return await EasyWrapper<PortalAccessRulesDTO>.RunAutoAsync<PortalAccessRulesDTO, string>(
                async () =>
            {
                var prop = await this.portalService.GetByKey(id);

                if (prop == null)
                {
                    throw new EasyException(System.Net.HttpStatusCode.NotFound,
                        Constants.ErrorCodes.Database.NotFound,
                        $"Portal rule with {id} not found");
                }

                return MappingProfile.MapperInstance.Map<PortalAccessRulesDTO>(prop);
            },
                null,
                null);
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<PortalAccessRulesDTO>>> GetAll()
        {
            var props = await this.portalService.Get();

            if (props == null)
            {
                throw new EasyException(System.Net.HttpStatusCode.NotFound,
                        Constants.ErrorCodes.Database.NotFound,
                        "portal access rules not found");
            }

            return props.Select(prop => MappingProfile.MapperInstance.Map<PortalAccessRulesDTO>(prop)).ToList();
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Create(PortalAccessRulesDTO model)
        {
            return await EasyWrapper<PortalAccessRulesDTO>.RunAutoAsync<PortalAccessRulesDTO, string>(
                async () =>
            {
                var newValue = MappingProfile.MapperInstance.Map<PortalAccessRules>(model);
                newValue = await this.portalService.Add(newValue);

                if (model == null)
                {
                    throw new EasyException(
                        System.Net.HttpStatusCode.NotFound,
                        Constants.ErrorCodes.Database.NotFound,
                        $"value {model.Id} not found");
                }

                return model;
            },
                null,
                null);
        }

        [HttpDelete]
        public async Task<IActionResult> Remove(PortalAccessRulesDTO model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
               async () =>
               {
                   await this.portalService.Remove(model);

                   return new VoidResponseDTO();
               },
               null,
               null);
        }

        [HttpPost("[action]")]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Filter(PortalFilterCriteria model)
        {
            return await EasyWrapper<LinqFilterResponse>.RunAutoAsync<LinqFilterResponse, object>(
                async () =>
            {
                return await this.portalService.LinqFilter(model);
            },
                null,
                null);
        }
    }
}
