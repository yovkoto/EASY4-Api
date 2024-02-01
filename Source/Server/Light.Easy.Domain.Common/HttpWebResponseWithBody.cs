namespace Light.Easy.Domain.Common
{
    using System.Net;

    public class HttpWebResponseWithBody
    {
        public HttpWebResponse Response { get; set; }

        public string RawBody { get; set; }
    }
}
