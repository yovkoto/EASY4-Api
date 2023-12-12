namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Mvc;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [ApiController]
    [Route("brand/[controller]")]
    public class CustomerController : EasyBaseController
    {
        private readonly IMongoService mongo;
        private readonly IBus bus;
        private readonly ILogger<CustomerController> logger;

        public CustomerController(
            IBus bus,
            IMongoService mongo,
            ILogger<CustomerController> logger)
        {
            this.mongo = mongo;
            this.bus = bus;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Login(OperationContextTyped<CustomerLogin> context)
        {
            return null;
            // using (var ctx = new EasyOperationService(this.mongo, EasyOperationService.Wrap(context)))
        }
    }
}
