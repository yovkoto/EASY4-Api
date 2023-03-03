namespace Light.Easy.Domain.Common.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Text;

    public static class IpHelper
    {
        public static string IpToString(this IPAddress ip)
        {
            var remoteIp = ip;

            if (remoteIp == null)
            {
                throw new ArgumentException("Remote IP is NULL, may due to missing ForwardedHeaders.");
            }

            if (remoteIp.IsIPv4MappedToIPv6)
            {
                remoteIp = remoteIp.MapToIPv4();
            }

            return remoteIp.ToString();
        }
    }
}
