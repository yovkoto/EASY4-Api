using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Core.Web.Mvc;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Light.Easy.Web.EPM.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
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
