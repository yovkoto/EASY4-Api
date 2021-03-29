namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.CustomerSearchModels;

    public interface ICustomerSearchService
    {
        Task<object> GetCustomers(CustomerRequestModel model, string sharedUrl);

        Task<object> GetLegacyMobile(CustomerRequestModel model);
    }
}
