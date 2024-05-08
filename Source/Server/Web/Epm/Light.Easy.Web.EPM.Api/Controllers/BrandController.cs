namespace Light.Easy.Web.EPM.Api.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.Domain;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BrandController : EasyBaseController
    {
        private readonly ILogger<BrandController> logger;

        private readonly IBrandService brandService;
        private readonly IProductService productService;
        private readonly ICache cache;

        public BrandController(
            IBrandService brandService,
            IProductService productService,
            ILogger<BrandController> logger,
            ICache cache) // : base(brandService)
        {
            this.logger = logger;
            this.brandService = brandService;
            this.productService = productService;
            this.cache = cache;
        }

        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<BrandDTO>>> List()
        {
            var brands = await this.brandService.Get();

            return EasyWrapper<List<BrandDTO>>.RunInner<List<BrandDTO>>(
                () =>
            {
                return MappingProfile.MapperInstance.Map<List<BrandDTO>>(brands);
            }, null);
        }

        [HttpGet]
        [Route("{brand}")]
        public async Task<IActionResult> GetSingle(string brand)
        {
            this.logger.LogInformation("epm get:" + brand);
            return await EasyWrapper<BrandDTO>.RunAuto<BrandDTO, object>(
                () =>
            {
                return this.brandService
                    .GetByKey(brand)
                    .GetAwaiter()
                    .GetResult()
                    .ToDTO();
            },
                null, null);

            // return this.Ok((await this.brandService.GetByKey(brand)).ToDTO());
        }

        [HttpGet]
        [Route("cache")]
        public async Task<IActionResult> GetCached() => await EasyWrapper<EpmCache>.RunAuto<EpmCache, object>(
                () =>
                {
                    return this.brandService.GetCache();
                },
                null, null);

        [HttpGet("{brand}/product/{productId}")]
        public async Task<IActionResult> Product(string brand, string productId)
        {
            return await EasyWrapper<ProductDTO>.RunAutoAsync<ProductDTO, object>(
                async () =>
            {
                var p = await this.productService.GetByKey(productId);

                if (p == null)
                {
                    throw new EasyException(
                        System.Net.HttpStatusCode.NotFound,
                        Constants.ErrorCodes.Database.NotFound,
                        $"product {productId} not found");
                }

                if (p.Brand.Key != brand)
                {
                    throw new EasyException(
                        System.Net.HttpStatusCode.BadRequest,
                        Constants.ErrorCodes.Database.DataMissmatch,
                        $"wrong brand");
                }

                return MappingProfile.MapperInstance.Map<ProductDTO>(p);
            },
                null, null);
        }

        [HttpGet("{brand}/getProductById/{productId}")]
        public async Task<IActionResult> GetProductById(string brand, int productId)
        {
            return await EasyWrapper<ProductDTO>.RunAutoAsync<ProductDTO, object>(
                async () =>
            {
                var p = await this.productService.GetById(productId);

                if (p == null)
                {
                    throw new EasyException(
                        System.Net.HttpStatusCode.NotFound,
                        Constants.ErrorCodes.Database.NotFound,
                        $"product {productId} not found");
                }

                if (p.Brand.Key != brand)
                {
                    throw new EasyException(
                        System.Net.HttpStatusCode.BadRequest,
                        Constants.ErrorCodes.Database.DataMissmatch,
                        $"wrong brand");
                }

                return MappingProfile.MapperInstance.Map<ProductDTO>(p);
            },
                null, null);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BrandDTO model)
        {
            var brand = MappingProfile.MapperInstance.Map<Brand>(model);
            brand = await this.brandService.Add(brand);

            return this.StatusCode(StatusCodes.Status201Created, brand.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(BrandDTO model)
        {
            await this.brandService.Update(MappingProfile.MapperInstance.Map<Brand>(model));

            return this.Ok();
        }

        [HttpDelete("id")]
        public async Task<IActionResult> Delete(int id)
        {
            await this.brandService.RemoveByKey(id);

            return this.Ok();
        }

        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        [HttpGet("[action]")]
        public async Task<IActionResult> Export()
        {
            var p = await this.brandService.Export();
            // return this.Ok(Newtonsoft.Json.JsonConvert.SerializeObject(p));
            return this.Ok(p);
        }
    }
}
