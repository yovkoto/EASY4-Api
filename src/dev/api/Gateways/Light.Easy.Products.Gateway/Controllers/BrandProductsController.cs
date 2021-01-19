namespace Light.Easy.Products.Gateway.Controllers
{
    using Light.Easy.Products.Gateway.Services;
    using Light.Easy.Domain.Infrastructure;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;
    using System;
    using Light.Easy.Products.Gateway.StateMachines;

    [ApiController]
    [Route("[controller]")]

    public class BrandProductsController : Controller
    {
        private readonly IBus publisher;
        private readonly IBrandService brandService;

        public BrandProductsController(IBus publisher, IBrandService brandService)
        {
            this.publisher = publisher;
            this.brandService = brandService;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            new[]
             {
                "vf",
                "otelo",
                "kabel",
                "dsl",
                "unity"
            }.ForEach(async brand =>
            {
                await Task.Delay(new Random().Next(500, 10000));

                var brandResponse = await this.brandService.GetBrand(brand);

                await this.publisher.Publish<IAddBrandProducts>(new
                {
                    ProductsId = brand,
                    Timestamp = DateTime.UtcNow,
                    BrandProducts = brandResponse
                });
            });


            return this.Ok();
        }
    }
}
