namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.BundleModels;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IBundleService
    {
        Task<object> GetBundleEligibility(BundleRequestModel headerModel, BundleEligibilityRequestModel bodyModel, string sharedUrl);
    }
}
