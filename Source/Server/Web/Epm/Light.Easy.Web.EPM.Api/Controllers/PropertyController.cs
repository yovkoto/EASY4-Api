namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return await EasyWrapper<PropertyTypeDTO>.RunAutoAsync<PropertyTypeDTO, string>(
                async () =>
            {
                var prop = await this.propertyService.GetByKey(id);

                if (prop == null)
                {
                    throw new EasyException(
                        System.Net.HttpStatusCode.NotFound,
                        Constants.ErrorCodes.Database.NotFound,
                        $"property {id} not found");
                }

                return MappingProfile.MapperInstance.Map<PropertyTypeDTO>(prop);
            },
                null,
                null);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePropertyValueForProduct(PropertyDTO model)
        {
            return await EasyWrapper<PropertyDTO>.RunAutoAsync<PropertyDTO, string>(
                async () =>
                {
                    var newValue = MappingProfile.MapperInstance.Map<ProductProperty>(model);
                    newValue = await this.propertyService.Add(newValue);

                    if (model == null)
                    {
                        throw new EasyException(
                            System.Net.HttpStatusCode.NotFound,
                            Constants.ErrorCodes.Database.NotFound,
                            $"Model is null");
                    }

                    return model;
                },
                null,
                null);
        }

        [HttpGet("{productId}/{propertyId}")]
        public async Task<IActionResult> GetProductValue(int productId, int propertyId)
        {
            return await EasyWrapper<PropertyDTO>.RunAutoAsync<PropertyDTO, string>(
                async () =>
            {
                var prop = await this.propertyService.GetProductPropertyValue(productId, propertyId);

                if (prop == null)
                {
                    throw new EasyException(
                        System.Net.HttpStatusCode.NotFound,
                        Constants.ErrorCodes.Database.NotFound,
                        $"value {productId}, {propertyId} not found");
                }

                return MappingProfile.MapperInstance.Map<PropertyDTO>(prop);
            },
                null,
                null);
        }

        [HttpPut]
        public async Task<IActionResult> Update(PropertyDTO dto)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
            {
                await this.propertyService.UpdatePropertyValue(dto);
                return new VoidResponseDTO();
            }, null, null);
        }
    }
}
