namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Microsoft.Extensions.Logging;

    public class ProductController : ReadController<Product, int>
    {
        private readonly ILogger<ProductController> logger;
        private readonly IProductService productService;

        public ProductController(
            IProductService productService,
            ILogger<ProductController> logger) : base(productService)
        {
            this.logger = logger;
            this.productService = productService;
        }
    }
}
