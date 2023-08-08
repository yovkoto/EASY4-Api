namespace Light.Easy.Domain.Common.Extensions
{
    using System.Net;

    public static class NetExtensions
    {
        public static string Normalize(this IPAddress value)
        {
            var ip = value.ToString();

            if (ip == "::1")
            {
                return "127.0.0.1";
            }

            if (ip.StartsWith("::ffff:"))
            {
                ip = ip.Replace("::ffff:", string.Empty);
            }

            return ip;
        }
    }
}
