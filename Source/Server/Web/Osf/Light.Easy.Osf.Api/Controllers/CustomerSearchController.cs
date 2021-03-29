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
        private const string Legacy = nameof(Legacy);


        private const string GetLegacyMobileUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Mobile);
        private const string GetSearchUrl = nameof(Search);


        private readonly ICustomerSearchService service;

        public CustomerSearchController(ICustomerSearchService service)
        {
            this.service = service;
        }

        [HttpGet(GetSearchUrl)] // /api/customersearch/search?
        public async Task<object> Search([FromQuery] CustomerRequestModel model)
            => await this.service.GetCustomers(model, PathSeparator + GetSearchUrl.ToLower());

        [HttpGet(GetLegacyMobileUrl)] // /api/customersearch/search/legacy/mobile?
        public async Task<object> Mobile([FromQuery] CustomerRequestModel model)
            => await this.service.GetCustomers(model, PathSeparator + GetSearchUrl.ToLower());
    }
}
