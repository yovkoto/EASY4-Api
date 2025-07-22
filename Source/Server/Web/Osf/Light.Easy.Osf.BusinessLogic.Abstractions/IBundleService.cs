namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.BundleModels;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System.Threading.Tasks;

    public interface IBundleService
    {
        Task<ApiResponse> GetBundleEligibility(BundleRequestModel headerModel, BundleEligibilityRequestModel bodyModel, string sharedUrl);
    }
}
