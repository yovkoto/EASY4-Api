namespace Light.Easy.Brand.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;

    /// <summary>
    /// This class is used to manage the responses from remote apis.
    /// </summary>
    /// <typeparam name="T">A type.</typeparam>
    public class ApiResponse<T> : IApiResponse<T>
        where T : class, new()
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
        where T : class, new()
    {
        public new EasyException Error { get; set; }
    }
}
