namespace Light.Easy.Osf.Domain.Common.Interfaces
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Utils;

    public interface IApiResponse
    {
        ApiError Error { get; set; }

        bool Ok { get; set; }

        public object Data { get; set; }

        NetResult Result { get; set; }

        Dictionary<string, string> Headers { get; set; }
    }

    public class ApiResponse : NetResult, IApiResponse
    {
        public ApiError Error { get; set; }

        public bool Ok { get; set; }

        public object Data { get; set; }

        public NetResult Result { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public string GetHeaders()
        {
            if (this.Headers == null)
            {
                return null;
            }

            return string.Join(Defaults.DefaultListSeparator, this.Headers.Select(x => $"{x.Key}={x.Value}").ToList());
        }
    }
}
