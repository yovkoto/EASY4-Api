namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.PcatEx;
    using System.IO;
    using System.Threading.Tasks;

    public interface IPcatExService
    {
        Task<ApiResponse> GetVersion(PcatExVersionRequestModel model, string sharedUrl = "/version");

        Task<ApiResponse> GetVersionMobile(PcatExVersionRequestModel model, string sharedUrl = "/version/mobile");

        Task<ApiResponse> GetVersionCable(PcatExVersionRequestModel model, string sharedUrl = "/version/cable");

        Task<ApiResponse> GetVersionFixed(PcatExVersionRequestModel model, string sharedUrl = "/version/fixed");

        Task<ApiResponse> GetCatalog(PcatExVersionRequestModel model, string sharedUrl = "/catalog");

        Task<ApiResponse> Process(PcatExVersionRequestModel model);
    }
}
