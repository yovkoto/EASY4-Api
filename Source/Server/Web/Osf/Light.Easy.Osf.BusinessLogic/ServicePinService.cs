namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Fraud.Abstractions;
    using Light.Easy.Fraud.Domain.Model;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.ServicePin;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;

    public class ServicePinService : IServicePinService
    {
        private readonly ILogger<ServicePinService> logger;
        private readonly IHttpHelperService httpHelperService;
        private readonly IOptionsMonitor<OsfSettings> settings;
        private readonly IFraudService fraudService;
        private readonly IConfiguration config;
        private readonly ICache cache;

        public ServicePinService(
            ILogger<ServicePinService> logger,
            IHttpHelperService httpHelperService,
            IOptionsMonitor<OsfSettings> settings,
            IConfiguration config,
            ICache cache)
        {
            this.logger = logger;
            this.httpHelperService = httpHelperService;
            this.settings = settings;
            this.config = config;
            this.cache = cache;
        }

        public async Task<ServicePinActiveResponse> Can(OperationContext oc)
        {
            var res = await this.httpHelperService.MakeRequest<ApiResponse>(
                new CanRequest()
                {
                    SkipOsfProperties = true,
                },
                this.settings.CurrentValue.ServicePin,
                "urn:vf-de-dxl-tmf:vf:mobile:ban:" + oc.Model.ToString() + "/pin/status",
                null,
                EOsfCasheType.AwsAuthToken);

            var spa = res.CastRaw<ServicePinActiveResponse>();
            if (!spa.Ok)
            {
                res.Error = new Easy.Domain.Common.Models.ApiError();
                res.Error.Status = 404;
            }

            if (res.Error != null)
            {
                spa.Error = EasyException.FromApi(res.Error);
            }

            return spa;
        }

        public async Task<ServicePinMask> Initiate(OperationContext oc)
            => (await this.httpHelperService.MakeRequest<ApiResponse>(
                new CanRequest()
                {
                    SkipOsfProperties = true,
                },
                this.settings.CurrentValue.ServicePin, "urn:vf-de-dxl-tmf:vf:mobile:ban:" + oc.Model.ToString() + "/pin/partialVerification",
                null,
                EOsfCasheType.AwsAuthToken)).CastRaw<ServicePinMask>();

        public async Task<ServicePinValidateResponse> Validate(string customerId, OperationContext oc)
            => (await this.httpHelperService.MakeRequest<ApiResponse>(
                new ValidateRequest()
                {
                    SkipOsfProperties = true
                },
                this.settings.CurrentValue.ServicePin, "urn:vf-de-dxl-tmf:vf:mobile:ban:" + customerId + "/pin/partialVerification",
                oc.Model,
                EOsfCasheType.AwsAuthToken,
                true,
                JsonHelper.Default)).CastRaw<ServicePinValidateResponse>();
    }
}
