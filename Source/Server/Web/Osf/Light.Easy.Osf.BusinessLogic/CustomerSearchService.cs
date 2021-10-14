namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;

    internal class CustomerSearchService : ICustomerSearchService
    {
        private readonly OsfSettings settings;
        private readonly IHttpHelperService httpHelperService;

        public CustomerSearchService(
            IOptionsMonitor<OsfSettings> settings,
            IHttpHelperService httpHelperService)
        {
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.httpHelperService = httpHelperService;
        }

        public async Task<ApiResponse> GetCustomers(CustomerRequestModel model, string sharedUrl)
            => await this.httpHelperService.MakeRequest<CustomerResponseModel>(model, settings.CustomerSearch, sharedUrl);
        public async Task<ApiResponse> GetCustomerLegacy(CustomerLegacyRequestModel model, string sharedUrl)
           => await this.httpHelperService.MakeRequest<CustomerLegacyResponseModel>(model, settings.CustomerSearch, sharedUrl);
        public async Task<ApiResponse> GetCustomerLegacyMobile(CustomerLegacyMobileRequestModel model, string sharedUrl)
            => await this.httpHelperService.MakeRequest<CustomerLegacyResponseModel>(model, settings.CustomerSearch, sharedUrl);
        public async Task<ApiResponse> GetCustomerLegacyFixed(CustomerLegacyFixedRequestModel model, string sharedUrl)
            => await this.httpHelperService.MakeRequest<CustomerLegacyResponseModel>(model, settings.CustomerSearch, sharedUrl);
        public async Task<ApiResponse> GetCustomerLegacyCable(CustomerLegacyCableRequestModel model, string sharedUrl)
        => await this.httpHelperService.MakeRequest<CustomerLegacyResponseModel>(model, settings.CustomerSearch, sharedUrl);
    }
}
