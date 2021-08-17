namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.CustomerSearchModels;

    public interface ICustomerSearchService
    {
        Task<object> GetCustomers(CustomerRequestModel model, string sharedUrl);

        Task<object> GetCustomerLegacy(CustomerLegacyRequestModel model, string sharedUrl);

        Task<object> GetCustomerLegacyMobile(CustomerLegacyMobileRequestModel model, string sharedUrl);

        Task<object> GetCustomerLegacyFixed(CustomerLegacyFixedRequestModel model, string sharedUrl);

        Task<object> GetCustomerLegacyCable(CustomerLegacyCableRequestModel model, string sharedUrl);
    }
}
