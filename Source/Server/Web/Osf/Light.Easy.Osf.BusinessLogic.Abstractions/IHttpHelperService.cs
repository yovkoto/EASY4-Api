namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.Settings;
    using System.Threading.Tasks;

    public interface IHttpHelperService
    {
        Task<ApiResponse> MakeRequest<T>(IOsfRequestModel model, APIsSettings settings, string sharedUrl, object data = null,
            Easy.Domain.Common.Enums.ECashType tokenType = Easy.Domain.Common.Enums.ECashType.awsAuthToken, bool appendQueryParametersFromModel = true);
    }
}
