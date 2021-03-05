namespace Light.Easy.Osf.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Newtonsoft.Json;

    internal class HttpHelperService : IHttpHelperService
    {
        public Task<string> GenerateQueryParameters(object model)
        {
            var json = JsonConvert.SerializeObject(model);
            var urlParameters = JsonConvert.DeserializeObject<IReadOnlyDictionary<string, string>>(json);

            var url = ParseUrl(urlParameters);

            return Task.Run(() => url);

            string ParseUrl(IReadOnlyDictionary<string, string> urlParameters)
            {
                return @$"?{string
                        .Join('&', urlParameters
                        .Where(x => x.Key != default && x.Value != default)
                        .Select(x => $"{SplitCamelCase(x.Key)}={x.Value}"))}";

                string SplitCamelCase(string input) => char.ToLower(input[0]) + input[1..];
            }
        }
    }
}
