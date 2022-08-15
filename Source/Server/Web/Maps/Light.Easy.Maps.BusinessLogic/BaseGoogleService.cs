namespace Light.Easy.Maps.BusinessLogic
{
    using Light.Easy.Maps.Domain;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System.Net.Http;

    public abstract class BaseGoogleService
    {
        protected readonly MapsSettings mapsSettings;
        protected readonly ILogger logger;
        protected readonly HttpClient httpClient;

        public BaseGoogleService(IOptionsMonitor<MapsSettings> settings, ILogger logger)
        {
            this.mapsSettings = settings.CurrentValue;
            this.logger = logger;
            this.httpClient = new HttpClient();
        }
    }
}
