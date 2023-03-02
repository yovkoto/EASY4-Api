namespace Light.Easy.Cron.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IHttpHelperCronService
    {
        Task<ApiResponse> MakeRequest<T>(string url, Dictionary<string, string> headers, string token, string data);
    }
}
