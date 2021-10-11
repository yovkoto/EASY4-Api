namespace Light.Easy.Osf.Domain.Common.Interfaces
{
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Utils;
 

    public interface IApiResponse
    {
        ApiError Error { get; set; }
        bool Ok { get; set; }
        public object Data { get; set; }
        NetResult Result { get; set; }
    }

    public class ApiResponse : NetResult, IApiResponse
    {
        public ApiError Error { get; set; }
        public bool Ok { get; set; }
        public object Data { get; set; }
        public NetResult Result { get; set; }
    }
}
