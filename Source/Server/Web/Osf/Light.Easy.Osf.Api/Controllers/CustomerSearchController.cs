namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class CustomerSearchController : ControllerBase
    {
        private const string PathSeparator = "/";
        private const string Legacy = "Legacy";

        private readonly ICustomerSearchService service;

        public CustomerSearchController(ICustomerSearchService service)
        {
            this.service = service;
        }

        [HttpGet(nameof(Search))]
        public async Task<object> Search([FromQuery] CustomerRequestModel model)
            => await this.service.GetCustomer(model);

        [HttpGet(nameof(Search) + PathSeparator + Legacy + PathSeparator + nameof(Mobile))]
        public async Task<object> Mobile([FromQuery] CustomerRequestModel model)
        {
            return await Task.FromResult(new object { });
        }
    }
}
