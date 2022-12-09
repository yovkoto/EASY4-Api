namespace Light.Easy.Maps.BusinessLogic
{
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Maps.Domain;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class PlaceDetailsService : BaseGoogleService, Abstractions.IPlaceDetailsService
    {
        public PlaceDetailsService(IOptionsMonitor<MapsSettings> settings, ILogger<PlaceDetailsService> logger) : base(settings, logger)
        {
        }

        public async Task<Address> FindDetails(string placeId)
        {
            string url = $"https://maps.googleapis.com/maps/api/place/details/json" +
                $"?components=country:de" +
                $"&place_id={placeId}" +
                $"&fields=address_component" +
                $"&language=de" +
                $"&key={this.mapsSettings.ApiKey}";

            var resp = await this.httpClient.GetAsync(url);
            Address response = new Address();
            if (resp.StatusCode == System.Net.HttpStatusCode.OK)
            {
                JObject obj = JObject.Parse(await resp.Content.ReadAsStringAsync());

                if ((string)obj["status"] == "OK" && obj["result"] != null && obj["result"]["address_components"] != null)
                {
                    var address_components = obj["result"]["address_components"] as JArray;
                    foreach (var item in address_components)
                    {
                        if (item["types"] != null)
                        {
                            var types = item["types"].ToObject<List<string>>();
                            if (types.Contains("locality"))
                            {
                                response.City = (string)item["long_name"];
                            }
                            else if (types.Contains("postal_code"))
                            {
                                response.Zip = (string)item["long_name"];
                            }
                            else if (types.Contains("street_number"))
                            {
                                response.Nr = (string)item["long_name"];
                            }
                            else if (types.Contains("route"))
                            {
                                response.Street = (string)item["long_name"];
                            }
                        }
                    }

                    return response;
                }
            }

            return null;
        }
    }
}
