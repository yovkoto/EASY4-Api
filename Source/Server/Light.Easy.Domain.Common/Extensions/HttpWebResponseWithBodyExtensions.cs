namespace Light.Easy.Domain.Common.Extensions
{
    using System.Text;

    public static class HttpWebResponseWithBodyExtensions
    {
        public static string GetResponseInfo(this HttpWebResponseWithBody response)
        {
            var builder = new StringBuilder();

            builder.AppendLine($"Url: {response.Response.ResponseUri}");
            builder.AppendLine($"Status Code: {(int)response.Response.StatusCode}");
            builder.AppendLine($"Headers: {response.Response.Headers.GetHeadersString()}");
            builder.AppendLine($"Response body raw: ${response.RawBody}");
            return builder.ToString();
        }
    }
}
