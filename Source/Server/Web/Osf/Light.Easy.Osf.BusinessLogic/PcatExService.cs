namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.PCat;
    using Light.Easy.Osf.Domain.PcatEx;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.IO;
    using System.Threading.Tasks;

    internal class PcatExService : IPcatExService
    {
        private readonly OsfSettings settings;
        private readonly IHttpHelperService httpHelperService;
        private readonly ILogger<PcatExService> logger;
        private readonly ICache cache;

        public PcatExService(
            IOptionsMonitor<OsfSettings> settings,
            IHttpHelperService httpHelperService,
            ICache cache, ILogger<PcatExService> logger)
        {
            this.cache = cache;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.httpHelperService = httpHelperService;
            this.logger = logger;
        }
        public async Task<ApiResponse> GetVersion(PcatExVersionRequestModel model, string sharedUrl)
          => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetVersionMobile(PcatExVersionRequestModel model, string sharedUrl)
         => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetVersionCable(PcatExVersionRequestModel model, string sharedUrl)
        => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetVersionFixed(PcatExVersionRequestModel model, string sharedUrl)
        => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<AllExportCatalogResponseModel> GetCatalog(PcatExVersionRequestModel model, string sharedUrl)
        {
            var pcatFileKey = $"{Easy.Domain.Common.Enums.EContainerNames.Osf}:{Easy.Domain.Common.Enums.ECashType.pcatCategory}:{model.osfChannel.ToLower()}";
            AllExportCatalogResponseModel result = await this.cache.GetObjectAsync<AllExportCatalogResponseModel>(pcatFileKey);
            if (result == null)
            {
                string fileName = model.osfChannel == Domain.Constants.OsfChannels.Telesales ? Domain.Constants.OsfChannels.TelesalesFileName : Domain.Constants.OsfChannels.Retail;
                result = JsonConvert.DeserializeObject<AllExportCatalogResponseModel>(File.ReadAllText(Path.Combine("Data", fileName)));
                await this.cache.SetObjectAsync(pcatFileKey, result);
            }
            return result;
        }

        public async Task<ApiResponse> Process(PcatExVersionRequestModel model, string sharedUrlVer, string sharedUrlCat)
        {
            this.logger.LogInformation("start export PCAT");
            //var x = await this.cache.GetObjectAsync<dynamic>($"Osf:pcatCategory:retail");
            var respVer = await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrlVer);
            if (respVer.Ok)
            {
                PcatExResponseModel versions = JsonConvert.DeserializeObject<PcatExResponseModel>(respVer.Data.ToString());
                if (versions != null)
                {
                    bool isNewVersion = false;
                    string versionsStr = string.Empty;
                    var versionKey = $"{Easy.Domain.Common.Enums.EContainerNames.Osf}:{Easy.Domain.Common.Enums.ECashType.pcatVersion}:{model.osfChannel.ToLower()}";
                    var pcatFileKey = $"{Easy.Domain.Common.Enums.EContainerNames.Osf}:{Easy.Domain.Common.Enums.ECashType.pcatCategory}:{model.osfChannel.ToLower()}";

                    PcatExResponseModel versionKeyValue = await this.cache.GetObjectAsync<PcatExResponseModel>(versionKey);
                    if (versionKeyValue == null)
                    {
                        isNewVersion = true;
                    }
                    else
                    { //to do change with linq join
                        foreach (var versionResp in versions.ExportCatalogResponse.versions)
                        {
                            foreach (var versionCash in versionKeyValue.ExportCatalogResponse.versions)
                            {
                                if (String.Equals(versionResp.stack.ToString(), versionCash.stack.ToString())
                                    && !String.Equals(versionResp.interface_version.ToString(), versionCash.interface_version.ToString()))
                                {
                                    versionsStr += $"stack:{versionResp.stack} version:{versionResp.interface_version}";
                                    isNewVersion = true;
                                }
                            }
                        }
                    }
                    var resp = new ApiResponse();
                    if (isNewVersion)
                    {
                        this.logger.LogInformation($"we have new pcat ver for download or we dont have it in our cache starting to export pcat ....{versionsStr}");
                        var respCat = await this.httpHelperService.MakeRequest<Stream>(model, settings.PcatExport, sharedUrlCat);
                        if (respCat.Ok && respCat.Data != null)
                        {
                            StreamReader reader = new StreamReader(respCat.Data as Stream);
                            string json = reader.ReadToEnd();
                            var testModel = JsonConvert.DeserializeObject<AllExportCatalogResponseModel>(json);

                            bool savedFile = false;
                            if (model.osfChannel == Domain.Constants.OsfChannels.Retail)
                            {
                                File.WriteAllText(Path.Combine("Data", Domain.Constants.OsfChannels.RetailFileName), json);
                                savedFile = true;
                            }
                            else if (model.osfChannel == Domain.Constants.OsfChannels.Telesales)
                            {
                                File.WriteAllText(Path.Combine("Data", Domain.Constants.OsfChannels.TelesalesFileName), json);
                                savedFile = true;
                            }

                            if (savedFile)
                            {
                                var isVersionWiritten = await this.cache.SetObjectAsyncResult(versionKey, versions);
                                var isFileWritten = await this.cache.SetObjectAsyncResult(pcatFileKey, testModel);

                                await this.cache.RemoveAsync(PCatService.CacheProductsKey);
                                this.logger.LogInformation("Cleared products cache");

                                this.logger.LogInformation("Export PCAT success");
                                if (isVersionWiritten && isFileWritten)
                                {
                                    resp.Raw = $"Done {versionsStr}";
                                    resp.Ok = true;
                                    return resp;
                                }
                            }
                            resp.Raw = $"New version saved {versionsStr}";
                        }
                        else
                        {
                            resp.Raw = $"No new version {versionsStr}";
                            this.logger.LogError("Cannot export PCAT");
                        }
                        return respCat;//api error
                    }
                    resp.Ok = true;
                    return resp;
                }
            }
            else
            {
                this.logger.LogError("cannot get pcat ver");
            }
            return respVer;// api error return
        }
    }
}
