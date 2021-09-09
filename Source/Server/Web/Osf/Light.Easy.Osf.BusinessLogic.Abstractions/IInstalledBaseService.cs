namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.InstalledBaseModels;

    public interface IInstalledBaseService
    {
        Task<object> GetCustomersInstalledBase(InstalledBaseRequestModel model, string sharedUrl);
        Task<object> GetCustomerInstalledBaseSearch(InstalledBaseSearchRequestModel model, string sharedUrl);
    }
}
