namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.PcatEx;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.Threading.Tasks;

    internal class PcatExService : IPcatExService
    {
        private readonly OsfSettings settings;
        private readonly IHttpHelperService httpHelperService;
        private readonly ICache cache;

        public PcatExService(
            IOptionsMonitor<OsfSettings> settings,
            IHttpHelperService httpHelperService,
            ICache cache)
        {
            this.cache = cache;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.httpHelperService = httpHelperService;
        }
        public async Task<ApiResponse> GetVersion(PcatExVersionRequestModel model, string sharedUrl)
          => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetVersionMobile(PcatExVersionRequestModel model, string sharedUrl)
         => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetVersionCable(PcatExVersionRequestModel model, string sharedUrl)
        => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetVersionFixed(PcatExVersionRequestModel model, string sharedUrl)
        => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetCatalog(PcatExVersionRequestModel model, string sharedUrl)
        => await this.httpHelperService.MakeRequest<PcatExCatalogResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> Process(PcatExVersionRequestModel model, string sharedUrlVer, string sharedUrlCat)
        {
            var respVer = await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrlVer);
            if (respVer.Ok)
            {
                var version = JsonConvert.DeserializeObject<PcatExResponseModel>(respVer.Data.ToString());
                if (version != null)
                {
                    await this.cache.SetObjectAsync("osf:pcat_version", version);

                    var respCat = await this.httpHelperService.MakeRequest<PcatExCatalogResponseModel>(model, settings.PcatExport, sharedUrlCat);
                   //var file = JsonConvert.DeserializeObject<PcatExCatalogResponseModel>(respCat.Data.ToString());
                    if (respCat != null)
                    {
                        await this.cache.SetObjectAsync("osf:pcat_file", respCat);
                    }
                }
            }
            return null;
        }
    }
}
