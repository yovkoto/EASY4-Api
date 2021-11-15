namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.PCat;
    using Light.Easy.Osf.Domain.PcatEx;
    using System.Threading.Tasks;

    public interface IPcatExService
    {
        Task<ApiResponse> GetVersion(PcatExVersionRequestModel model, string sharedUrl);

        Task<ApiResponse> GetVersionMobile(PcatExVersionRequestModel model, string sharedUrl);

        Task<ApiResponse> GetVersionCable(PcatExVersionRequestModel model, string sharedUrl);

        Task<ApiResponse> GetVersionFixed(PcatExVersionRequestModel model, string sharedUrl);

        Task<AllExportCatalogResponseModel> GetCatalog(PcatExVersionRequestModel model, string sharedUrl);
        Task<ApiResponse> Process(PcatExVersionRequestModel model, string sharedUrlVer, string sharedUrlCat);
    }
}
