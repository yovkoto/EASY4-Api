namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Web.EPM.BusinessLogic;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Microsoft.AspNetCore.Http;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Configuration;
    using Microsoft.AspNetCore.Authorization;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BrandController : EasyBaseController
    {
        private readonly ILogger<BrandController> logger;

        private readonly IBrandService brandService;
        private readonly IProductService productService;

        public BrandController(
            IBrandService brandService,
            IProductService productService,
            ILogger<BrandController> logger) //: base(brandService)
        {
            this.logger = logger;
            this.brandService = brandService;
            this.productService = productService;
        }

        [HttpGet("list")]
        public ActionResult<IEnumerable<BrandDTO>> List()
        {
            return this.Ok((this.brandService.Get()).To<BrandDTO>());
        }

        [HttpGet]
        [Route("{brand}")]
        public async Task<IActionResult> GetSingle(string brand)
        {
            logger.LogInformation("epm get:" + brand);
            return await EasyWrapper<BrandDTO>.RunAuto<BrandDTO, object>(() =>
            {
                return this.brandService
                    .GetByKey(brand)
                    .GetAwaiter()
                    .GetResult()
                    .ToDTO();
            },
            null, null);
            //return this.Ok((await this.brandService.GetByKey(brand)).ToDTO());
        }


        [HttpGet("{brand}/product/{productId}")]
        public async Task<IActionResult> Product(string brand, string productId)
        {
            return await EasyWrapper<ProductDTO>.RunAutoAsync<ProductDTO, object>(async () =>
            {
                var p = await this.productService.GetByKey(productId);

                if (p == null)
                {
                    throw new EasyException(System.Net.HttpStatusCode.NotFound,
                        Constants.ErrorCodes.Database.NotFound,
                        $"product {productId} not found");
                }

                if (p.Brand.Key != brand)
                {
                    throw new EasyException(System.Net.HttpStatusCode.BadRequest,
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

            return StatusCode(StatusCodes.Status201Created, brand.Id);
        }


        [HttpPut]
        public async Task<IActionResult> Update(BrandDTO model)
        {
            await this.brandService.Update(MappingProfile.MapperInstance.Map<Brand>(model));

            return Ok();
        }

        [HttpDelete("id")]
        public async Task<IActionResult> Delete(int id)
        {
            await this.brandService.RemoveByKey(id);

            return Ok();
        }

        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]

        [HttpGet("[action]")]
        public async Task<IActionResult> Export()
        {
            var p = await this.brandService.Export();

           return Ok(Newtonsoft.Json.JsonConvert.SerializeObject(p));

            return Ok(p);
        }
    }
}
