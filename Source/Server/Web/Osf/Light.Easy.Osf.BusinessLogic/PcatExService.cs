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
                PcatExResponseModel versions = JsonConvert.DeserializeObject<PcatExResponseModel>(respVer.Data.ToString());
                if (versions != null)
                {
                    bool isNewVersion = false;
                    var versionKey = $"osf:pcat_version";
                    //var pcatFileKey = $"osf:pcat_file";
                    PcatExResponseModel versionKeyValue = await this.cache.GetObjectAsync<PcatExResponseModel>(versionKey);
                    if (versionKeyValue == null)
                    {
                        isNewVersion = true;
                    }
                    else
                    {
                        foreach (var versionResp in versions.ExportCatalogResponse.versions)
                        {
                            foreach (var versionCash in versionKeyValue.ExportCatalogResponse.versions)
                            {
                                if (String.Equals(versionResp.stack.ToString(), versionCash.stack.ToString())
                                    && !String.Equals(versionResp.interface_version.ToString(), versionCash.interface_version.ToString()))
                                {
                                    isNewVersion = true;
                                }
                            }
                        }
                    }
                    if (isNewVersion)
                    {
                        await this.cache.SetObjectAsync(versionKey, versions);
                        return await this.httpHelperService.MakeRequest<PcatExCatalogResponseModel>(model, settings.PcatExport, sharedUrlCat, default, "All_Retail.json");
                        //if (respCat != null)
                        //{
                        //    return respCat
                        // await this.cache.SetObjectAsync(pcatFileKey, respCat);
                        //dynamic respCatx = JsonConvert.DeserializeObject<dynamic>(respCat.Data.ToString());
                        //var companies = await JsonSerializer.DeserializeAsync<dynamic>(respCat.ToString);
                        //string msg = await System.Text.Json.JsonSerializer.DeserializeAsync<PcatExCatalogResponseModel>(respCat.Result.Raw.);
                        //await this.cache.SetObjectAsync(pcatFileKey, JsonConvert.DeserializeObject<PcatExResponseModel>(respCat.Result.Raw.ToString()));
                        //}
                    }
                    var resp = new ApiResponse();
                    resp.Raw = "No new version";
                    resp.Ok = true;
                    return resp;
                }
            }
            return respVer;// api error return
        }
    }
}
