namespace Light.Easy.Maps.BusinessLogic
{
    using Light.Easy.Maps.BusinessLogic.Models.Responses.Json;
    using Light.Easy.Maps.Domain;
    using Light.Easy.Maps.Domain.Messaging;
    using Light.Easy.Maps.Domain.Messaging.PlaceSearch;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System.Linq;
    using System.Threading.Tasks;

    public class PlaceSearchService : BaseGoogleService, Abstractions.IPlaceSearchService
    {
        public PlaceSearchService(IOptionsMonitor<MapsSettings> settings, ILogger<PlaceSearchService> logger) : base(settings, logger)
        {
        }

        public async Task<FindPlaceResponse> FindAddress(AutocompleteRequest autocompleteRequest)
        {
            string url = $"https://maps.googleapis.com/maps/api/place/findplacefromtext/json?components=country:de&fields=formatted_address&inputtype=textquery&input={autocompleteRequest.SearchedAddress}&language=de&types=geocode&key={this.mapsSettings.ApiKey}";
            FindPlaceResponse response = new FindPlaceResponse();
            var resp = await this.httpClient.GetAsync(url);

            if (resp.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string jsonRaw = await resp.Content.ReadAsStringAsync();
                FindPlaceJsonResponse auto = JsonConvert.DeserializeObject<FindPlaceJsonResponse>(jsonRaw);

                if (auto.Status == "OK" && auto.Candidates != null && auto.Candidates.Count > 0)
                {
                    response.IsFound = true;
                    response.FormattedAddresses = auto.Candidates.Select(x => x.formatted_address).ToArray();
                }
            }

            return response;
        }
    }
}
