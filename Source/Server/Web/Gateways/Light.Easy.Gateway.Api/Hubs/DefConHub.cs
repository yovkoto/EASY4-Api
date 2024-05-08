namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using Light.Easy.Domain.Common;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    [Authorize]
    public class DefConHub : BaseHub<DefConHub>
    {
        public DefConHub(
            ILogger<DefConHub> logger,
            IServiceScopeFactory resolver,
            IHubContext<DefConHub> hubContext)
            : base(logger, resolver, hubContext)
        {
        }

        public override object GetId() => Constants.Hubs.DefCon;
    }
}
