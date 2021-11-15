namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.Settings;
    using System.Threading.Tasks;

    public interface IHttpHelperService
    {

        Task<ApiResponse> MakeRequest<T>(IOsfRequestModel model, APIsSettings settings, string sharedUrl, dynamic data = null, string downlodaFileName = null);
    }
}
