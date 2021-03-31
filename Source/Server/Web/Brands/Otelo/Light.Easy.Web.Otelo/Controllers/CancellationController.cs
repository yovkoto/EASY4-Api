namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Store.Web;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;

    [ApiController]
    [Route("{controller}")]
    public class CancellationController : WebStoreController
    {
        IBrandContainerService brandService;
        //ICustomerService customerService;

        public CancellationController(IBrandContainerService brandService)
        {
            this.brandService = brandService;
            //this.customerService = customerService;
        }

        [HttpGet(nameof(Termination))]
        public async Task<object> Termination()
        {
            throw new NotImplementedException();
        }

        [HttpGet(nameof(Dismissal))]
        public async Task<object> Dismissal()
        {
            throw new NotImplementedException();
        }
    }
}
