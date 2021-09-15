namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Microsoft.AspNetCore.Mvc;

    public class CustomerSearchController : ApiController
    {
        private const string GetSearchUrl = nameof(Search);
        private const string GetLegacyUrl = nameof(Legacy);
        private const string GetLegacyMobileUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Mobile);
        private const string GetLegacyFixedUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Fixed);
        private const string GetLegacyCableUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Cable);

        private readonly ICustomerSearchService service;

        public CustomerSearchController(ICustomerSearchService service)
        {
            this.service = service;
        }

        [HttpGet(GetSearchUrl)] // /customersearch/search?
        public async Task<object> Search([FromQuery] CustomerRequestModel model)
            => await this.service.GetCustomers(model, PathSeparator + GetSearchUrl.ToLower());

        [HttpGet(GetLegacyUrl)] // /customersearch/search/legacy?
        public async Task<object> Legacy([FromQuery] CustomerLegacyRequestModel model)
            => await this.service.GetCustomerLegacy(model, PathSeparator + GetLegacyUrl.ToLower());

        [HttpGet(GetLegacyMobileUrl)] // /customersearch/search/legacy/mobile?
        public async Task<object> Mobile([FromQuery] CustomerLegacyMobileRequestModel model)
            => await this.service.GetCustomerLegacyMobile(model, PathSeparator + GetLegacyMobileUrl.ToLower());

        [HttpGet(GetLegacyFixedUrl)] // /customersearch/search/legacy/fixed?
        public async Task<object> Fixed([FromQuery] CustomerLegacyFixedRequestModel model)
          => await this.service.GetCustomerLegacyFixed(model, PathSeparator + GetLegacyFixedUrl.ToLower());

        [HttpGet(GetLegacyCableUrl)] // /customersearch/search/legacy/cable?
        public async Task<object> Cable([FromQuery] CustomerLegacyCableRequestModel model)
          => await this.service.GetCustomerLegacyCable(model, PathSeparator + GetLegacyCableUrl.ToLower());
    }
}
