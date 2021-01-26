namespace Light.Easy.Products.Gateway.Controllers
{
    using Light.Easy.Products.Gateway.Services;
    using Light.Easy.Products.Gateway.StateMachines;
    using Light.Easy.Products.Gateway.StateMachines.Brand;
    using Light.Easy.Products.Gateway.StateMachines.Listener;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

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
            var sw = new Stopwatch();
            sw.Start();

            var listenerId = Guid.NewGuid();

            await this.publisher.Publish<INotifyListener>(new
            {
                ListenerId = listenerId
            });

            var brands = new[]
             {
                "vf",
                "otelo",
                "kabel",
                "dsl",
                "unity"
            };

            foreach (var brand in brands.AsParallel())
            {
                var brandRequestId = Guid.NewGuid();
                Console.WriteLine(brand + " is requested with id " + brandRequestId);

                await this.publisher.Publish<IBrandRequestSended>(new
                {
                    BrandRequestId = brandRequestId,
                    BrandRequestListenerId = listenerId
                });

                var brandResponse = await this.brandService.GetBrand(brand);

                await this.publisher.Publish<IBrandResponseReceived>(new
                {
                    BrandRequestId = brandRequestId,
                    BrandRequestListenerId = listenerId,
                    Brand = brandResponse
                });
            }

            var now = DateTime.UtcNow;
            Console.WriteLine(
                Environment.NewLine
                + now +
                Environment.NewLine);

            Console.WriteLine(sw.Elapsed);
            sw.Stop();

            return this.Ok("requested: " + now);
        }
    }
}
