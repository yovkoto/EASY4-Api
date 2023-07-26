namespace Light.Easy.Brand.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;

    /// <summary>
    /// This class is used to manage the responses from remote apis
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ApiResponse<T> // : IApiResponse<T>
    {
        public T Data { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public NetResult Result { get; set; }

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
