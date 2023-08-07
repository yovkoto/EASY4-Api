namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.InstalledBaseModels;

    public interface IInstalledBaseService
    {
        Task<ApiResponse> GetCustomersInstalledBase(InstalledBaseRequestModel model, string sharedUrl);

        Task<ApiResponse> GetCustomerInstalledBaseSearch(InstalledBaseSearchRequestModel model, string sharedUrl);
    }
}
