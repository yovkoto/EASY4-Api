namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using System.Linq;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Web.EPM.Domain;

    [Route("[controller]")]
    public class ProductController : ReadController<Product, string>
    {
        private readonly IProductService productService;
        private readonly IHardwareService hardwareService;
        private readonly IOptionService optionService;

        public ProductController(
            IProductService productService,
            IHardwareService hardwareService,
            IOptionService optionService) : base(productService)
        {
            this.productService = productService;
            this.hardwareService = hardwareService;
            this.optionService = optionService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var r = (await base.Get());

            //var t = r.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList();

            return Ok(r.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList());
        }
        //=> Ok((await base.Get()).Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList());

        [HttpPost]
        public async Task<IActionResult> Create(ProductDTO model)
        {
            var product = MappingProfile.MapperInstance.Map<Product>(model);
            product = await this.productService.Add(product);

            return StatusCode(StatusCodes.Status201Created, product.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(ProductDTO model)
        {
            await this.productService.Update(MappingProfile.MapperInstance.Map<Product>(model));

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await this.productService.RemoveByKey(id);

            return Ok();
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Export(string id)
        {
            var p = await this.productService.Export(id);
            return Ok(p);
        }
    }
}
