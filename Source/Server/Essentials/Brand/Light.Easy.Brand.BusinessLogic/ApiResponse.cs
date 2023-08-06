namespace Light.Easy.Brand.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;

    /// <summary>
    /// This class is used to manage the responses from remote apis
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ApiResponse<T> : IApiResponse<T>
    {
        public T Data { get; set; }

        public ApiError Error { get; set; }

        public bool Ok { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public NetResult Result { get; set; }

        public object Context { get; set; }

        public string GetHeaders()
        {
            if (this.Headers == null)
            {
                return null;
            }

            return string.Join(Defaults.DefaultListSeparator, this.Headers.Select(x => $"{x.Key}={x.Value}").ToList());
        }
    }

    public class ApiResponseWithError<T> : ApiResponse<T>
    { 
        public new EasyException Error { get; set; }
    }
}
