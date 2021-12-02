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
    using System.Text;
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
        public async Task<ApiResponse> GetVersion(PcatExVersionRequestModel model, string sharedUrl = "/version")
        {
            if (model.External)
            {
                return await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);
            }
            else
            {
                var versionFileName = $"{Easy.Domain.Common.Enums.EContainerNames.osf}_{Easy.Domain.Common.Enums.ECashType.pcatVersion}_{model.osfChannel.ToLower()}.json";
                string filePath = Path.Combine("Data", versionFileName);

                if (!File.Exists(filePath))
                {
                    throw new Easy.Domain.Shared.Error.EasyException(Easy.Domain.Common.Constants.ErrorCodes.Container.Osf.OsfPcatVerBlobFileMissing);
                }

                return new ApiResponse() { Data = JsonConvert.DeserializeObject<PcatExResponseModel>(File.ReadAllText(filePath)) };
            }
        }

        public async Task<ApiResponse> GetVersionMobile(PcatExVersionRequestModel model, string sharedUrl = "/version/mobile")
         => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetVersionCable(PcatExVersionRequestModel model, string sharedUrl = "/version/cable")
        => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetVersionFixed(PcatExVersionRequestModel model, string sharedUrl = "/version/fixed")
        => await this.httpHelperService.MakeRequest<PcatExResponseModel>(model, settings.PcatExport, sharedUrl);

        public async Task<ApiResponse> GetCatalog(PcatExVersionRequestModel model, string sharedUrl = "/catalog")
        {
            if (model.External)
            {
                var resp = await this.httpHelperService.MakeRequest<Stream>(model, settings.PcatExport, sharedUrl);
                return resp;
            }
            else
            {
                string filePath;
                if (model.osfChannel.Equals(Domain.Constants.OsfChannels.Telesales))
                {
                    filePath = $"Data/{Domain.Constants.OsfChannels.TelesalesFileName}";
                }
                else
                {
                    filePath = $"Data/{Domain.Constants.OsfChannels.RetailFileName}";
                }

                if (!File.Exists(filePath))
                {
                    throw new Easy.Domain.Shared.Error.EasyException(Easy.Domain.Common.Constants.ErrorCodes.Container.Osf.OsfPcatBlobFileMissing);
                }

                Stream fileStream = File.OpenRead(filePath);
                return new ApiResponse() { Data = fileStream };
            }
        }

        public async Task<ApiResponse> Process(PcatExVersionRequestModel model)
        {
            this.logger.LogInformation("start export PCAT");

            model.External = true;

            var respVer = await this.GetVersion(model);

            if (respVer.Ok)
            {
                PcatExResponseModel remoteVersions = JsonConvert.DeserializeObject<PcatExResponseModel>(respVer.Data.ToString());
                if (remoteVersions != null)
                {
                    bool isNewVersion = false;
                    string versionsStr = string.Empty;
                    var versionFileName = $"{Easy.Domain.Common.Enums.EContainerNames.osf}_{Easy.Domain.Common.Enums.ECashType.pcatVersion}_{model.osfChannel.ToLower()}.json";
                    string versionFilePath = Path.Combine("Data", versionFileName);
                    var pcatFileKey = $"{Easy.Domain.Common.Enums.EContainerNames.osf}:{Easy.Domain.Common.Enums.ECashType.pcatCategory}:{model.osfChannel.ToLower()}";

                    if (!File.Exists(versionFilePath))
                    {
                        isNewVersion = true;
                    }
                    else
                    { //to do change with linq join
                        PcatExResponseModel localVersions = JsonConvert.DeserializeObject<PcatExResponseModel>(File.ReadAllText(versionFilePath, Encoding.Default));
                        foreach (var remoteVer in remoteVersions.ExportCatalogResponse.versions)
                        {
                            // use this in kibana to define version chart diagram
                            this.logger.LogInformation("RemotePcatVer: {PcatStack} {PcatVerDate}", remoteVer.stack, remoteVer.date);

                            foreach (var localVer in localVersions.ExportCatalogResponse.versions)
                            {
                                this.logger.LogInformation("LocalPcatVer: {PcatStack} {PcatVerDate}", remoteVer.stack, remoteVer.date);

                                if (string.Equals(remoteVer.stack.ToString(), localVer.stack.ToString(), StringComparison.OrdinalIgnoreCase)
                                    && !string.Equals(remoteVer.date.ToString(), localVer.date.ToString(), StringComparison.OrdinalIgnoreCase))
                                {
                                    versionsStr += $"stack:{remoteVer.stack} version:{remoteVer.date}";
                                    isNewVersion = true;
                                    break;
                                }
                            }
                            if (isNewVersion)
                            {
                                break;
                            }
                        }
                    }
                    var resp = new ApiResponse();
                    if (isNewVersion)
                    {
                        this.logger.LogInformation($"we have new pcat ver for download or we dont have it in our cache starting to export pcat ....{versionsStr}");
                        var respCat = await this.GetCatalog(model);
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
                                File.WriteAllText(versionFilePath, JsonConvert.SerializeObject(remoteVersions));
                                var isFileWritten = await this.cache.SetObjectAsyncResult(pcatFileKey, testModel);

                                await this.cache.RemoveAsync(PCatService.CacheProductsKey);
                                this.logger.LogInformation("Cleared products cache");

                                this.logger.LogInformation("Export PCAT success");
                                if (isFileWritten)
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
