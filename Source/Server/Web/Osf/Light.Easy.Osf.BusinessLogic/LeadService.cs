namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Lead.Request.App;
    using Light.Easy.Osf.Domain.Lead.Request.External;
    using Light.Easy.Osf.Domain.Lead.Response;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class LeadService : ILeadService
    {
        private const string SessionKey = "lead:0";
        private readonly ISessionService sessionService;
        private readonly OsfSettings settings;

        public LeadService(ISessionService sessionService, IOptionsMonitor<OsfSettings> settings)
        {
            this.sessionService = sessionService;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
        }

        public async Task<CreateLeadResponse> CreateLead(CreateLeadExternalRequest request)
        {
            var net = new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = this.settings.Lead.Url + "/sobjects/lead",
                ContentType = HttpContentType.ApplicationJson,
                Headers = this.settings.Lead.Headers,
                Data = JsonConvert.SerializeObject(request),
            };

            var raw = await this.ExecuteRequest(net, ErrorCodes.Container.Osf.SearchLeadRequestError);

            return JsonConvert.DeserializeObject<CreateLeadResponse>(raw);
        }

        public async Task<SearchLeadResponse> SearchLead(SearchLeadAppRequest request)
        {
            var externalRequest = MappingProfile.MapperInstance.Map<SearchLeadExternalRequest>(request);

            var net = new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = this.settings.Lead.Url + "/parameterizedSearch",
                ContentType = HttpContentType.ApplicationJson,
                Headers = this.settings.Lead.Headers,
                Data = JsonConvert.SerializeObject(externalRequest),
            };

            var raw = await this.ExecuteRequest(net, ErrorCodes.Container.Osf.SearchLeadRequestError);

            return JsonConvert.DeserializeObject<SearchLeadResponse>(raw);
        }

        private async Task<string> ExecuteRequest(NetRequest net, string errorCode)
        {
            var failedAuthorization = false;

            request:
            var session = await this.sessionService.FindSession(SessionKey);

            net.Headers[HttpHeaders.Authorization] = $"{session.TokenType} {session.Token}";

            var res = NetHelper.Run(net);

            if (res.EnsureSuccessStatusThrowable())
            {
                return res.Raw;
            }

            if (!failedAuthorization && res.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await this.sessionService.RemoveSession(SessionKey);
                failedAuthorization = true;
                goto request;
            }

            throw new EasyException(errorCode);
        }
    }
}
