namespace Light.Easy.Products.Gateway.Controllers
{
    using Light.Easy.Products.Gateway.Services;
    using Light.Easy.Domain.Infrastructure;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;
    using System;
    using Light.Easy.Products.Gateway.StateMachines;
    using System.Threading;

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
            var listenerId = Guid.NewGuid();

            await this.publisher.Publish<INotifyListener>(new
            {
                ListenerId = listenerId
            });

            //Console.WriteLine(Environment.NewLine);
            new[]
             {
                "vf",
                "otelo",
                "kabel",
                "dsl",
                "unity"
            }.ForEach(async brand =>
            {
                var brandRequestId = Guid.NewGuid();
                Console.WriteLine(brand + " is requested with id " + brandRequestId);

                await this.publisher.Publish<IBrandRequestSended>(new
                {
                    BrandRequestId = brandRequestId,
                    BrandRequestListenerId = listenerId
                });

                //var brandResponse = await this.brandService.GetBrand(brand);

                var rmd = new Random().Next(1000, 7000);
                Task.Delay(rmd);
                //Thread.Sleep(rmd);

                await this.publisher.Publish<IBrandResponseReceived>(new
                {
                    BrandRequestId = brandRequestId,
                    BrandRequestListenerId = listenerId,
                    IsSucceeded = rmd % 2 == 0 ? "Succeeded" : "Unsucceeded"
                });
            });

            var now = DateTime.UtcNow;
            Console.WriteLine(
                Environment.NewLine
                + now + 
                Environment.NewLine);
            return this.Ok("requested: " + now);
        }
    }
}
