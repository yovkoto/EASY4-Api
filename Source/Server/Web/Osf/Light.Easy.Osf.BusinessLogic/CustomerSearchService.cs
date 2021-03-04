namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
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

        public CustomerSearchService(IOptions<OsfSettings> settings, ISessionService service)
        {
            this.settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
            this.service = service;
        }

        public async Task<object> GetCustomer(CustomerRequestModel model)
        {
            var token = await this.service.FindSession(model.Id);
            this.settings.CustomerSearch.Headers[Constants.HttpHeaders.Authorization] += token.Token;

            var json = JsonConvert.SerializeObject(model);
            var urlParameters = JsonConvert.DeserializeObject<IReadOnlyDictionary<string, string>>(json);

            var url = ParseUrl(urlParameters);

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

            string ParseUrl(IReadOnlyDictionary<string, string> urlParameters)
            {
                return @$"{this.settings.CustomerSearch.Url}?{string
                        .Join('&', urlParameters
                        .Where(x => x.Key != default && x.Value != default)
                        .Select(x => $"{SplitCamelCase(x.Key)}={x.Value}"))}";

                string SplitCamelCase(string input) => char.ToLower(input[0]) + input[1..];
            }
        }

        public Task<object> GetLegacyMobile(CustomerRequestModel param)
        {
            throw new NotImplementedException();
        }
    }
}
