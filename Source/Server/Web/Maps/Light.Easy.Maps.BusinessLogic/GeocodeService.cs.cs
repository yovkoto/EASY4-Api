namespace Light.Easy.Maps.BusinessLogic
{
    using Light.Easy.Maps.BusinessLogic.Abstractions;
    using Light.Easy.Maps.Domain;
    using Microsoft.Extensions.Options;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Net.Http;
    using Newtonsoft.Json;
    using Light.Easy.Maps.BusinessLogic.Models.Responses.Json;
    using Light.Easy.Maps.Domain.Messaging;

    public class GeocodeService : IGeocodeService
    {
        private readonly MapsSettings mapsSettings;
        private readonly ILogger<GeocodeService> logger;
        private readonly HttpClient httpClient;

        public GeocodeService(IOptionsMonitor<MapsSettings> settings, ILogger<GeocodeService> logger)
        {
            this.mapsSettings = settings.CurrentValue;
            this.logger = logger;
            this.httpClient = new HttpClient();
        }

        public async Task<GeocodeResponse> GeocodeAddress(IGeocodeRequestMessage address)
        {
            string url = $"https://maps.googleapis.com/maps/api/geocode/json?address={address.Street}, {address.Zip} {address.City}, Germany&key={this.mapsSettings.ApiKey}";
            try
            {
                var resp = await this.httpClient.GetAsync(url);
                GeocodeResponse response = new GeocodeResponse();

                if (resp.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string jsonRaw = await resp.Content.ReadAsStringAsync();
                    var geo = JsonConvert.DeserializeObject<GeoJsonResponse>(jsonRaw);
                    if (geo.Status == "OK" && geo.Results != null && geo.Results.Length > 0)
                    {
                        var result = geo.Results[0];
                        if (result.Geometry != null && result.Geometry.Location != null
                            && result.Geometry.Location.Lat != 0 && result.Geometry.Location.Lng != 0)
                        {
                            response.IsFound = true;
                            response.Latitude = result.Geometry.Location.Lat;
                            response.Longitude = result.Geometry.Location.Lng;
                        }
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());
                throw;
            }
        }
    }
}
