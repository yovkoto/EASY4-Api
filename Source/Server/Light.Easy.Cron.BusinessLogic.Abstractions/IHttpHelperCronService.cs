namespace Light.Easy.Cron.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.Common.Interfaces;

    public interface IHttpHelperCronService
    {
        Task<ApiResponse> MakeRequest<T>(string url, Dictionary<string, string> headers, string token, string data);
    }
}
