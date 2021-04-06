namespace Light.Easy.Brand.BusinessLogic
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common;
    using System.Linq;
    
    /// <summary>
    /// This class is used to manage the responses from remote apis
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ApiResponse<T> //: IApiResponse<T>
    {
        public T data { get; set; }

        public Dictionary<string, string> headers { get; set; }

        public string GetHeaders()
        {
            if (this.headers == null)
                return null;

            return string.Join(Defaults.DefaultListSeparator, this.headers.Select(x => $"{x.Key}={x.Value}").ToList());
        }
    }
}
