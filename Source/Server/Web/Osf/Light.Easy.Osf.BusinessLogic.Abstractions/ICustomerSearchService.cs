namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.CustomerSearchModels;

    public interface ICustomerSearchService
    {
        Task<object> GetCustomer(CustomerRequestModel param);

        Task<object> GetLegacyMobile(CustomerRequestModel param);
    }
}
