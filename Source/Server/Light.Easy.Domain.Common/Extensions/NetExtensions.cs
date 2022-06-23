namespace Light.Easy.Domain.Common.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Text;

    public static class NetExtensions
    {
        public static string Normalize(this IPAddress value)
        {
            var ip = value.ToString();

            if (ip == "::1")
                return "127.0.0.1";

            return ip;
        }
    }
}
