namespace Light.Easy.Maps.BusinessLogic
{
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Maps.BusinessLogic.Abstractions;
    using Light.Easy.Maps.Domain;
    using Light.Easy.Maps.Domain.Messaging;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json.Linq;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class PlaceSearchService : BaseGoogleService, IPlaceSearchService
    {
        private readonly IPlaceDetailsService placeDetailsService;

        public PlaceSearchService(IPlaceDetailsService placeDetailsService, IOptionsMonitor<MapsSettings> settings, ILogger<PlaceSearchService> logger) : base(settings, logger)
        {
            this.placeDetailsService = placeDetailsService;
        }

        public async Task<List<Address>> FindAddress(AutocompleteRequest autocompleteRequest)
        {
            string url = $"https://maps.googleapis.com/maps/api/place/findplacefromtext/json" +
                $"?components=country:de" +
                $"&inputtype=textquery" +
                $"&input={autocompleteRequest.SearchedAddress}" +
                $"&language=de" +
                $"&types=geocode" +
                $"&key={this.mapsSettings.ApiKey}";

            var resp = await this.httpClient.GetAsync(url);

            if (resp.StatusCode == System.Net.HttpStatusCode.OK)
            {
                JObject obj = JObject.Parse(await resp.Content.ReadAsStringAsync());
                var candidates = obj["candidates"] as JArray;
                if ((string)obj["status"] == "OK" && candidates != null && candidates.HasValues)
                {
                    var addresses = new List<Address>(candidates.Count);

                    foreach (var item in candidates)
                    {
                        if (item["place_id"] != null)
                        {
                            Address addr = await this.placeDetailsService.FindDetails((string)item["place_id"]);
                            if (addr != null)
                            {
                                addresses.Add(addr);
                            }
                        }
                    }
                    return addresses.Count > 0 ? addresses : null;
                }
            }

            return null;
        }
    }
}
