namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.DataAccess.Abstractions;
    using Light.Easy.Osf.Domain.Entities;
    using Light.Easy.Osf.Domain.Lead;
    using Light.Easy.Osf.Domain.Lead.Request;
    using Light.Easy.Osf.Domain.Lead.Request.App;
    using Light.Easy.Osf.Domain.Lead.Request.External;
    using Light.Easy.Osf.Domain.Lead.Response;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class LeadService : ILeadService
    {
        private const string SessionKey = "lead:0";
        private readonly ISessionService sessionService;
        private readonly ILeadRepository leadRepository;
        private readonly OsfSettings settings;
        private readonly ILogger<LeadService> logger;

        public LeadService(
            ISessionService sessionService,
            ILeadRepository leadRepository,
            IOptionsMonitor<OsfSettings> settings,
            ILogger<LeadService> logger)
        {
            this.sessionService = sessionService;
            this.leadRepository = leadRepository;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.logger = logger;
        }

        public async Task<EasyList<CreateLeadResponseObject>> CreateLead(CreateLeadAppRequest request)
        {
            var result = new List<CreateLeadResponseObject>();
            var net = new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = this.settings.Lead.Url + "/sobjects/lead",
                ContentType = HttpContentType.ApplicationJson,
                Headers = this.settings.Lead.Headers,
            };

            for (int i = 0; i < request.ProductInterests.Count; i++)
            {
                var current = MappingProfile.MapperInstance.Map<CreateLeadExternalRequest>(request);
                current.ProductInterest = LeadUtils.GermanEnglishLeadValuesMap[request.ProductInterests[i].Key];
                current.NextAction = LeadUtils.GermanEnglishLeadValuesMap[request.ProductInterests[i].NextAction];
                current.Provider = request.ProductInterests[i].Provider;
                current.MonthlyRate = request.ProductInterests[i].MonthlyRate;
                current.ProvisionEnd = request.ProductInterests[i].ProvisionEnd;
                current.SalesChannel = request.ProductInterests[i].SalesChannel;
                
                net.Data = JsonConvert.SerializeObject(current);

                var responseObject = await this.ExecuteRequest<CreateLeadResponseObject>(net, ErrorCodes.Container.Osf.CreateLeadRequestError);
                result.Add(responseObject);

                this.logger.LogInformation($"Created Lead - Id: {responseObject.Id}, Data: {JsonConvert.SerializeObject(net.Data)}");

                await this.leadRepository.Add(new Lead
                {
                    Id = default,
                    RequestId = request.RequestId,
                    Username = request.Username,
                    ProcessId = request.ProcessId,
                    Msisdn = request.Phone,
                    LeadSource = request.PortalLeadSource,
                });
            }

            return new EasyList<CreateLeadResponseObject>
            {
                Data = result
            };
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

            var response = await this.ExecuteRequest<SearchLeadResponse>(net, ErrorCodes.Container.Osf.SearchLeadRequestError);

            // Needed because of the strange lms msisdn format
            foreach (var record in response.SearchRecords)
            {
                if (record.Phone.StartsWith("0049"))
                {
                    record.Phone = $"0{record.Phone[4..]}";
                }

                this.logger.LogInformation($"Search Lead - Id: {record.LeadId}, Data: {JsonConvert.SerializeObject(externalRequest)}");
            }

            return response;
        }

        public async Task<SearchLeadResponseMsisdn> SearchLeadByMsisdn(SearchLeadAppRequest request)
        {
            // We need this because lms require strange format for the msisdn
            request.Q = $"00{MsisdnHelper.ToGermanMsisdn(request.Q)}";
            var searchLeadResponse = await this.SearchLead(request);

            if (searchLeadResponse.SearchRecords == null || searchLeadResponse.SearchRecords.Count == 0)
            {
                return null;
            }

            var result = MappingProfile.MapperInstance.Map<SearchLeadResponseMsisdn>(searchLeadResponse.SearchRecords.First());

            result.ProductInterests = searchLeadResponse.SearchRecords
                .Select(x => new ProductInterest
                {
                    Key = x.ProductInterest,
                    LeadId = x.Id,
                    ProvisionEnd = x.ProvisionEnd,
                    MonthlyRate = x.MonthlyRate,
                    NextAction = x.NextAction,
                    Provider = x.Provider
                })
                .ToList();

            result.ProductInterests.ForEach(record =>
            {
                this.logger.LogInformation($"Search Lead - Id: {record.LeadId}, Data: {JsonConvert.SerializeObject(request)}");
            });

            return result;
        }

        public async Task UpdateLead(UpdateLeadAppRequest request)
        {
            var externalRequest = MappingProfile.MapperInstance.Map<UpdateLeadExternalRequest>(request);

            foreach (var interest in request.ProductInterests)
            {
                externalRequest.NextAction = interest.NextAction;
                externalRequest.Provider = interest.Provider;
                externalRequest.MonthlyRate = interest.MonthlyRate;
                externalRequest.ProvisionEnd = interest.ProvisionEnd;

                var net = new NetRequest()
                {
                    Method = HttpMethod.Patch,
                    Url = this.settings.Lead.Url + $"/sobjects/lead/{interest.LeadId}",
                    ContentType = HttpContentType.ApplicationJson,
                    Headers = this.settings.Lead.Headers,
                    Data = JsonConvert.SerializeObject(externalRequest),
                };


                var responseObject = await this.ExecuteRequest<ApiError>(net, ErrorCodes.Container.Osf.UpdateLeadRequestError);

                if (string.IsNullOrEmpty(request.DiscardReason))
                {
                    this.logger.LogInformation($"Updated Lead - Id: {interest.LeadId}, Data: {JsonConvert.SerializeObject(externalRequest)}");
                }
                else
                {
                    this.logger.LogInformation($"Deleted Lead - Id: {interest.LeadId}, Data: {JsonConvert.SerializeObject(externalRequest)}");
                }
            }
        }

        private async Task<T> ExecuteRequest<T>(NetRequest net, string errorCode)
            where T : class, IApiError
        {
            var failedAuthorization = false;

            request:
            var session = await this.sessionService.FindSession(SessionKey);

            net.Headers[HttpHeaders.Authorization] = $"{session.TokenType} {session.Token}";

            var res = NetHelper.Run(net);

            if (res.EnsureSuccessStatusThrowable())
            {
                return JsonConvert.DeserializeObject<T>(res.Raw);
            }

            // Used when we change the urls in the configuration because if the last token has not expired we get unauthorized error
            if (!failedAuthorization && res.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await this.sessionService.RemoveSession(SessionKey);
                failedAuthorization = true;
                goto request;
            }

            List<LeadError> errorResponse = JsonConvert.DeserializeObject<List<LeadError>>(res.Raw);
            if (errorResponse != null)
            {
                var apiError = new ApiError
                {
                    Title = string.Join("\r\n", errorResponse.Select(e => e.Message)),
                    Status = (int)res.StatusCode,
                    Detail = new ApiErrorDetail
                    {
                        Title = "Fehler",
                        Code = string.Join(";", errorResponse.Select(e => e.ErrorCode)),
                        Text = string.Join("\r\n", errorResponse.Select(e => e.Message))
                    }
                };
                throw new EasyException(errorCode, apiError);
            }

            throw new EasyException(errorCode);
        }
    }
}
