namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;

    internal class CustomerSearchService : ICustomerSearchService
    {
        private readonly OsfSettings settings;
        private readonly ISessionService service;
        private readonly IHttpHelperService httpHelperService;

        public CustomerSearchService(
            IOptions<OsfSettings> settings,
            ISessionService service,
            IHttpHelperService httpHelperService)
        {
            this.settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
            this.service = service;
            this.httpHelperService = httpHelperService;
        }

        public async Task<object> GetCustomers(CustomerRequestModel model, string sharedUrl)
        {
            var token = await this.service.FindSession(model.Id);
            this.settings.CustomerSearch.Headers[Constants.HttpHeaders.Authorization] += token.Token;

            var url = $"{this.settings.CustomerSearch.Url}{sharedUrl}{await this.httpHelperService.GenerateQueryParameters(model)}";


            var res = NetHelper.Run(new NetRequest
            {
                Url = url,
                Headers = this.settings.CustomerSearch.Headers,
            });

            return res.Response switch
            {
                null => JsonConvert.DeserializeObject(res.Raw),
                _ => JsonConvert.DeserializeObject<CustomerResponseModel>(res.Raw)
            };
        }

        public Task<object> GetLegacyMobile(CustomerRequestModel param)
        {
            throw new NotImplementedException();
        }
    }
}
