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
                    var versionKey = $"osf:pcat_version:{model.osfChannel}";
                    var pcatFileKey = $"osf:pcat_file:{model.osfChannel}";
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
                    var resp = new ApiResponse();
                    if (isNewVersion)
                    {
                        await this.cache.SetObjectAsync(versionKey, versions);
                        //return await this.cache.SetObjectAsync(pcatFileKey,this.httpHelperService.MakeRequest<PcatExCatalogResponseModel>(model, settings.PcatExport, sharedUrlCat).Result);
                        var respCat = await this.httpHelperService.MakeRequest<PcatExCatalogResponseModel>(model, settings.PcatExport, sharedUrlCat);
                        if (respCat.Ok)
                        {
                            await this.cache.SetObjectAsync(pcatFileKey, respCat.Data);
                            resp.Raw = "Done";
                            resp.Ok = true;
                            return resp;
                        }
                        return respCat;//api error
                    }
                    resp.Raw = "No new version";
                    resp.Ok = true;
                    return resp;
                }
            }
            return respVer;// api error return
        }
    }
}
