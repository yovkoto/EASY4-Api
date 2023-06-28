namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Amazon.Auth.AccessControlPolicy;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.EPM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class PropertyController : EasyBaseController
    {
        private readonly IPropertyService propertyService;

        public PropertyController(IPropertyService propertyService)
        {
            this.propertyService = propertyService;
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<PropertyTypeDTO>>> GetAll()
        {
            var props = await this.propertyService.Get();

            return props.Select(prop => MappingProfile.MapperInstance.Map<PropertyTypeDTO>(prop)).ToList();
        }
    }
}
