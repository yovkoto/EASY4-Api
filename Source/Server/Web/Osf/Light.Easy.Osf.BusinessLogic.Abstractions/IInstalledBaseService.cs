namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using System.Threading.Tasks;

    public interface IInstalledBaseService
    {
        Task<ApiResponse> GetCustomersInstalledBase(InstalledBaseRequestModel model, string sharedUrl);

        Task<ApiResponse> GetCustomerInstalledBaseSearch(InstalledBaseSearchRequestModel model, string sharedUrl);
    }
}
