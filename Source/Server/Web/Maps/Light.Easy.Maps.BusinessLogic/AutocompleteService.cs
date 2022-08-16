namespace Light.Easy.Maps.BusinessLogic
{
    using Light.Easy.Maps.BusinessLogic.Abstractions;
    using Light.Easy.Maps.BusinessLogic.Models.Responses.Json;
    using Light.Easy.Maps.Domain;
    using Light.Easy.Maps.Domain.Messaging;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System.Threading.Tasks;

    public class AutocompleteService : BaseGoogleService, IAutocompleteService
    {
        public AutocompleteService(IOptionsMonitor<MapsSettings> settings, ILogger<GeocodeService> logger) : base(settings, logger)
        {
        }

        public async Task<AutocompleteResponse> FindAddress(AutocompleteRequest autocompleteRequest)
        {
            string url = $"https://maps.googleapis.com/maps/api/place/autocomplete/json?components=country:de&input={autocompleteRequest.SearchedAddress}&language=de&types=geocode&key={this.mapsSettings.ApiKey}";
            AutocompleteResponse response = new AutocompleteResponse();
            var resp = await this.httpClient.GetAsync(url);

            if (resp.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string jsonRaw = await resp.Content.ReadAsStringAsync();
                AutocompleteJsonResponse auto = JsonConvert.DeserializeObject<AutocompleteJsonResponse>(jsonRaw);
                if (auto.Status == "OK" && auto.Predictions != null && auto.Predictions.Length > 0)
                {
                    response.IsFound = true;
                    response.Predictions = auto.Predictions;
                }
            }

            return response;
        }
    }
}
