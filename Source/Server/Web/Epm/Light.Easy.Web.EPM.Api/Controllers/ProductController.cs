namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class ProductController : ReadController<Product, int>
    {
        private readonly ILogger<ProductController> logger;
        private readonly IProductService productService;
        private readonly IHardwareService hardwareService;
        private readonly IOptionService optionService;

        public ProductController(
            IProductService productService,
            IHardwareService hardwareService,
            IOptionService optionService,
            ILogger<ProductController> logger) : base(productService)
        {
            this.logger = logger;
            this.productService = productService;
            this.hardwareService = hardwareService;
            this.optionService = optionService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Basket(Tree selection)
        {
            List<ProductDTO> products = new List<ProductDTO>();

            foreach (var c in selection.Children)
            {
                var p = MappingProfile.MapperInstance.Map<ProductDTO>(await this.productService.GetByKey(c.Id));

                var h = MappingProfile.MapperInstance.Map<HardwareDTO>(await this.hardwareService.GetByKey(c.Children[0].Id));

                p.Hardware = new List<HardwareDTO>() { h };

                if (c.Children[0].Children.Count > 0)
                {
                    p.Options = new List<OptionDTO>();

                    foreach (var cc in c.Children[0].Children)
                    {
                        var o = MappingProfile.MapperInstance.Map<OptionDTO>(await this.optionService.GetByKey(cc.Id));

                        p.Options.Add(o);
                    }
                }
                    products.Add(p);
                
            }

            return Ok(products);
        }
    }
}
