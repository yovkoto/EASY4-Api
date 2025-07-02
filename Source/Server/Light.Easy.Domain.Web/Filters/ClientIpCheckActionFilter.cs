namespace Light.Easy.Domain.Web.Filters
{
    using Light.Easy.Domain.Shared.Models.Auth;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;

    public class ClientIpCheckActionFilter : ActionFilterAttribute
    {
        private readonly ILogger<ClientIpCheckActionFilter> logger;
        private readonly List<IPAddress> ipAddresses;

        public ClientIpCheckActionFilter(IpSafeList safeList, ILogger<ClientIpCheckActionFilter> logger)
        {
            this.ipAddresses = safeList.IpAddresses.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(IPAddress.Parse).ToList();
            this.logger = logger;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var remoteIp = context.HttpContext.Connection.RemoteIpAddress;
            if (remoteIp == null)
            {
                throw new ArgumentException("Remote IP is NULL, may due to missing ForwardedHeaders.");
            }

            if (remoteIp.IsIPv4MappedToIPv6)
            {
                remoteIp = remoteIp.MapToIPv4();
            }

            if (!this.ipAddresses.Contains(remoteIp))
            {
                this.logger.LogWarning($"Forbidden Request from IP: {remoteIp}");
                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
