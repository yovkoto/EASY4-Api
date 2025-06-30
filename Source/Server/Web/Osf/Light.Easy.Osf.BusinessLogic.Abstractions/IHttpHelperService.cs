namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Newtonsoft.Json;
    using System.Threading.Tasks;

    public interface IHttpHelperService
    {
        Task<ApiResponse> MakeRequest<T>(IOsfRequestModel model, APIsSettings settings, string sharedUrl, object data = null,
            Easy.Domain.Common.Enums.EOsfCasheType tokenType = Easy.Domain.Common.Enums.EOsfCasheType.AwsAuthToken, bool appendQueryParametersFromModel = true, JsonSerializerSettings serializerSettings = null);
    }
}
