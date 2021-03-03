namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Text.RegularExpressions;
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
            var urlParameters = new (string Key, string Value)[]
            {
                ( nameof(model.Originator).ToLower(), model.Originator ),
                ( nameof(model.CorrelationId), model.CorrelationId ),
                ( nameof(model.Id), model.Id ),
                (default, default)
            };

            var url = ParseUrl(urlParameters);

            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = url,
                Headers = this.settings.CustomerSearch.Headers,
                ContentType = Constants.HttpContentType.ApplicationJson
            });

            return res.Response switch
            {
                null => res.Raw,
                _ => JsonConvert.DeserializeObject<CustomerResponseModel>(res.Raw)
            };

            string ParseUrl((string Key, string Value)[] urlParameters)
            {
                return @$"{this.settings.CustomerSearch.Url}?{string
                        .Join("&", urlParameters
                        .Where(x => x.Key != default && x.Value != default)
                        .Select(x => $"{SplitCamelCase(x.Key)}={x.Value}"))}";

                string SplitCamelCase(string input) => char.ToLower(input[0]) + input[1..];
            }

        }
    }
}
