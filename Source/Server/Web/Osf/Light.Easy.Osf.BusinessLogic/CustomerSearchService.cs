namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;

    internal class CustomerSearchService : ICustomerSearchService
    {
        private readonly OsfSettings settings;
        private readonly IHttpHelperService httpHelperService;

        public CustomerSearchService(
            IOptions<OsfSettings> settings,
            IHttpHelperService httpHelperService)
        {
            this.settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
            this.httpHelperService = httpHelperService;
        }

        public async Task<object> GetCustomers(CustomerRequestModel model, string sharedUrl)
            => await this.httpHelperService.MakeRequest<CustomerResponseModel>(model, settings.CustomerSearch, sharedUrl);
        public async Task<object> GetCustomerLegacy(CustomerLegacyRequestModel model, string sharedUrl)
           => await this.httpHelperService.MakeRequest<CustomerLegacyResponseModel>(model, settings.CustomerSearch, sharedUrl);
        public async Task<object> GetCustomerLegacyMobile(CustomerLegacyMobileRequestModel model, string sharedUrl)
            => await this.httpHelperService.MakeRequest<CustomerLegacyResponseModel>(model, settings.CustomerSearch, sharedUrl);
        public async Task<object> GetCustomerLegacyFixed(CustomerLegacyFixedRequestModel model, string sharedUrl)
            => await this.httpHelperService.MakeRequest<CustomerLegacyResponseModel>(model, settings.CustomerSearch, sharedUrl);
        public async Task<object> GetCustomerLegacyCable(CustomerLegacyCableRequestModel model, string sharedUrl)
        => await this.httpHelperService.MakeRequest<CustomerLegacyResponseModel>(model, settings.CustomerSearch, sharedUrl);
    }
}
