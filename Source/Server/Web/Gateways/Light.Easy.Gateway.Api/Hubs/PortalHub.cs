namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    [Authorize]
    public class PortalHub : BaseHub<PortalHub>
    {
        public PortalHub(
            IServiceProvider services,
            ILogger<PortalHub> logger,
            IServiceScopeFactory resolver)
            : base(services, logger, resolver)
        public async Task SomeHubMethod(string message, string windowId, string connectionId, string username)
        {
            await SendMessageToSpecificUser(username, windowId, message, "ReceiveMessage");
        }
    }   
        }

        public override object GetId() => Constants.Hubs.Portal;

        public async Task SomeHubMethod(string message, string windowId, string connectionId, string username)
        {
            await this.SendMessageToSpecificUser(username, windowId, message, "ReceiveMessage");
        }
    }
}
