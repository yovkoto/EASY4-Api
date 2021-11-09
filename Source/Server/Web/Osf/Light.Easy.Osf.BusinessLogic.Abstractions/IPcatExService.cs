namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.PcatEx;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IPcatExService
    {
        Task<ApiResponse> GetVersion(PcatExVersionRequestModel model, string sharedUrl);

        Task<ApiResponse> GetVersionMobile(PcatExVersionRequestModel model, string sharedUrl);

        Task<ApiResponse> GetVersionCable(PcatExVersionRequestModel model, string sharedUrl);

        Task<ApiResponse> GetVersionFixed(PcatExVersionRequestModel model, string sharedUrl);

        Task<ApiResponse> GetCatalog(PcatExVersionRequestModel model, string sharedUrl);
        Task<ApiResponse> Process(PcatExVersionRequestModel model, string sharedUrlVer, string sharedUrlCat);
    }
}
