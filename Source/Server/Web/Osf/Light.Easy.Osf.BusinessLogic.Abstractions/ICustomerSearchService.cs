namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.CustomerSearchModels;

    public interface ICustomerSearchService
    {
        Task<ApiResponse> GetCustomers(CustomerRequestModel model, string sharedUrl);

        Task<ApiResponse> GetCustomerLegacy(CustomerLegacyRequestModel model, string sharedUrl);

        Task<ApiResponse> GetCustomerLegacyMobile(CustomerLegacyMobileRequestModel model, string sharedUrl);

        Task<ApiResponse> GetCustomerLegacyFixed(CustomerLegacyFixedRequestModel model, string sharedUrl);

        Task<ApiResponse> GetCustomerLegacyCable(CustomerLegacyCableRequestModel model, string sharedUrl);
    }
}
