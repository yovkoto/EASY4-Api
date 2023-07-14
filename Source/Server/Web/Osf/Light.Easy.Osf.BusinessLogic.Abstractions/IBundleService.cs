namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.BundleModels;
    using Light.Easy.Osf.Domain.Common.Interfaces;

    public interface IBundleService
    {
        Task<ApiResponse> GetBundleEligibility(BundleRequestModel headerModel, BundleEligibilityRequestModel bodyModel, string sharedUrl);
    }
}
