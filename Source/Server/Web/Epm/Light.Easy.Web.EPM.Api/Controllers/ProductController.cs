namespace Light.Easy.Web.EPM.Api.Controllers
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
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.EPM.Domain.Filter;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class ProductController : ReadController<Product, string>
    {
        private readonly IProductService productService;
        private readonly IHardwareService hardwareService;
        private readonly IOptionService optionService;

        public ProductController(
            IProductService productService,
            IHardwareService hardwareService,
            IOptionService optionService)
            : base(productService)
        {
            this.productService = productService;
            this.hardwareService = hardwareService;
            this.optionService = optionService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var r = await base.Get();

            // var t = r.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList();
            return this.Ok(r.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList());
        }

        // => Ok((await base.Get()).Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList());
        [HttpGet]
        [Route("[action]/{productKey}")]
        public async Task<IActionResult> GetProductByKey(string productKey)
        {
            return await EasyWrapper<ProductDTO>.RunAutoAsync<ProductDTO, string>(
                async () =>
            {
                var product = await this.productService.GetByKey(productKey);

                if (product == null)
                {
                    throw new EasyException(
                        System.Net.HttpStatusCode.NotFound,
                        Constants.ErrorCodes.Database.NotFound,
                        $"product {productKey} not found");
                }

                return MappingProfile.MapperInstance.Map<ProductDTO>(product);
            },
                null,
                null);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductDTO model)
        {
            var product = MappingProfile.MapperInstance.Map<Product>(model);
            product = await this.productService.Add(product);

            return this.StatusCode(StatusCodes.Status201Created, product.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(ProductDTO model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
            {
                await this.productService.Update(MappingProfile.MapperInstance.Map<Product>(model));
                return new VoidResponseDTO();
            }, null, null);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await this.productService.RemoveByKey(id);

            return this.Ok();
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Cached(string id) => this.Ok(await this.productService.GetCached(id));

        [HttpPost("~/[controller]/v2/filter")]
        [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> FilterV2(ProductFilterCriteria model)
        {
            return await EasyWrapper<LinqFilterResponse>.RunAutoAsync<LinqFilterResponse, object>(
                async () =>
            {
                return await this.productService.LinqFilter(model);
            },
                null, null);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetProductFamilies()
        {
            return await EasyWrapper<EasyList<ProductFamilyDTO>>.RunAutoAsync<EasyList<ProductFamilyDTO>, object>(
                async () =>
            {
                var prodFamily = await this.productService.GetProductFamiliesNames();

                var prodFamilyDTOs = MappingProfile.MapperInstance.Map<IEnumerable<ProductFamily>, IEnumerable<ProductFamilyDTO>>(prodFamily);
                return new EasyList<ProductFamilyDTO>(prodFamilyDTOs);
            }, null, null);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetCmExport()
        {
            return await EasyWrapper<EasyList<GetCmSupport>>.RunAutoAsync<EasyList<GetCmSupport>, object>(
                async () =>
            {
                var productsCm = await this.productService.GetCmExport();

                var productsCmMapper = MappingProfile.MapperInstance.Map<IEnumerable<GetCmSupport>>(productsCm);

                return new EasyList<GetCmSupport>(productsCmMapper);
            }, null, null);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetProductCategories()
        {
            return await EasyWrapper<EasyList<ProductCategoryDTO>>.RunAutoAsync<EasyList<ProductCategoryDTO>, object>(
                async () =>
            {
                var prodCategory = await this.productService.GetProductCategories();
                var prodCategoryDTOs = MappingProfile.MapperInstance.Map<IEnumerable<ProductCategory>, IEnumerable<ProductCategoryDTO>>(prodCategory);

                return new EasyList<ProductCategoryDTO>(prodCategoryDTOs);
            }, null, null);
        }
    }
}
