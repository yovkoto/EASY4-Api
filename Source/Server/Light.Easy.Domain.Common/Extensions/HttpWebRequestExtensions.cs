namespace Light.Easy.Domain.Common.Extensions
{
    using System.Net;
    using System.Text;

    public static class HttpWebRequestExtensions
    {
        public static string GetRequestInfo(this HttpWebRequest request, string body = "")
        {
            var builder = new StringBuilder();

            builder.AppendLine($"Url: {request.RequestUri}");
            builder.AppendLine($"Method: {request.Method}");
            builder.AppendLine($"Headers: {request.Headers.GetHeadersString()}");

            builder.AppendLine(body);
            return builder.ToString();
        }
    }
}
