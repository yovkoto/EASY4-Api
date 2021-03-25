namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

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
