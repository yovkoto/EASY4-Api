namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using Light.Easy.Domain.Common;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    [Authorize]
    public class DefConHub : BaseHub<DefConHub>
    {
        public DefConHub(
            IServiceProvider services,
            ILogger<DefConHub> logger,
            IServiceScopeFactory resolver)
            : base(services, logger, resolver)
        {
        }

        public override object GetId() => Constants.Hubs.Portal;
    }
}
