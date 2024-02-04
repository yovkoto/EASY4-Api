namespace Light.Easy.Domain.Common.Services
{
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    /// <summary>
    /// This object will handle automatic api-calls and logs.
    /// </summary>
    public class LogApiService
    {
        private readonly IBus bus;

        private readonly ILogger<LogApiService> logger;

        public LogApiService(
            IBus bus,
            ILogger<LogApiService> logger)
        {
            this.bus = bus;

            this.logger = logger;
        }

        public async Task<NetResult> RunAsync(
            NetRequest request,
            OperationContext operation)
        {
            // 2023-10-01 sm add the model, since it may be changed during PrepareRequest
            var log = new LogWebRequest()
            {
                Request = request.Data == null ? null : JsonHelper.Serialize(request.Data, JsonHelper.LogReduced)
            };

            NetResult result = new NetResult()
            {
                Request = request
            };

            try
            {
                log.KId = operation.KId;
                log.Url = request.Url;
                log.OperationId = operation.Id;
                log.ParentId = operation.ParentId;
                log.Container = ContainerContext.Current.Configuration.AppKey;
                log.Username = operation.Principal?.Identity.Name;
                log.Method = request.Method.ToString();
                log.RequestHeaders = request.GetHeaders();
                log.Request = request.Data == null ? null : JsonConvert.SerializeObject(request.Data);

                var httpClient = new HttpClient();

                if (operation.Principal != null)
                {
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation(Constants.Security.Authorization, operation.Principal?.GetToken());
                }

                var content = request.HasContent ? new StringContent(JsonConvert.SerializeObject(request.Data, JsonHelper.RawIndented), Encoding.UTF8, request.ContentType) : null;

                HttpResponseMessage response = null;

                if (request.Method == HttpMethod.Post)
                {
                    response = await httpClient.PostAsync(request.Url, content);
                }
                else if (request.Method == HttpMethod.Put)
                {
                    response = await httpClient.PutAsync(request.Url, content);
                }
                else if (request.Method == HttpMethod.Patch)
                {
                    response = await httpClient.PatchAsync(request.Url, content);
                }
                else if (request.Method == HttpMethod.Get)
                {
                    response = await httpClient.GetAsync(request.Url);
                }
                else
                {
                    throw new EasyException(ErrorCodes.App.NotImplemented);
                }

                log.Response = await response.Content.ReadAsStringAsync();

                result.StatusCode = response.StatusCode;

                log.HttpCode = (int)response.StatusCode;

                log.ResponseHeaders = this.GetResponseHeaders(response);

                result.Raw = log.Response;
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, $"{this.GetCurrentMethod()} failed");

                log.Response = ex.ToDetailedString();
            }

            log.Ended = DateTime.Now;

            await this.bus.Publish<LogWebRequest>(log);

            return result;
        }

        private string GetResponseHeaders(HttpResponseMessage response)
        {
            List<string> res = new List<string>();

            if (response.Headers != null)
            {
                foreach (var h in response.Headers)
                {
                    if (h.Value != null)
                    {
                        res.Add($"{h.Key}={string.Join(Defaults.DefaultValueSeparator, h.Value)}");
                    }
                }
            }

            return string.Join(Defaults.DefaultListSeparator, res);
        }
    }
}
