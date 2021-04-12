namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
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

        [HttpGet(GetSearchUrl)] // /customersearch/search?
        public async Task<object> Search([FromQuery] CustomerRequestModel model)
            => await this.service.GetCustomers(model, PathSeparator + GetSearchUrl.ToLower());

        [HttpGet(GetLegacyMobileUrl)] // /customersearch/search/legacy/mobile?
        public async Task<object> Mobile([FromQuery] CustomerRequestModel model)
            => await this.service.GetCustomers(model, PathSeparator + GetSearchUrl.ToLower());
    }
}
