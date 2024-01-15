namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Microsoft.AspNetCore.Authorization;

    [Authorize]
    public class PortalHub : BaseHub
    {
        public PortalHub(IServiceProvider services)
            : base(services)
        {
        }

        public override object GetId() => Constants.Hubs.Portal;

        public async Task SomeHubMethod(string message, string windowId, string connectionId, string username)
        {
            await SendMessageToSpecificUser(username, windowId, message, "ReceiveMessage");
        }
    }
}
