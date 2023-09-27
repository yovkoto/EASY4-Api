namespace Light.Easy.Gateway.Api.Hubs
{
    using Light.Easy.Domain.Shared;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.SignalR;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Threading.Tasks;

    [Authorize]
    public class PortalHub : Hub
    {
        public static ConcurrentDictionary<string, List<string>> ConnectedUsers = new ConcurrentDictionary<string, List<string>>();

        public override Task OnConnectedAsync()
        {
            Trace.TraceInformation("MapHub started. ID: {0}", this.Context.ConnectionId);

            string userName = this.Context.User.Identity.Name;

            ConnectedUsers.TryGetValue(userName, out List<string> existingUserConnectionIds);

            existingUserConnectionIds ??= new List<string>();

            existingUserConnectionIds.Add(this.Context.ConnectionId);

            ConnectedUsers.TryAdd(userName, existingUserConnectionIds);

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            string userName = this.Context.User.Identity.Name;

            ConnectedUsers.TryGetValue(userName, out List<string> existingUserConnectionIds);

            existingUserConnectionIds.Remove(this.Context.ConnectionId);

            if (existingUserConnectionIds.Count != 0)
            {
                return base.OnDisconnectedAsync(exception);
            }

            // if there are no connections for the user,
            // just delete the userName key from the ConnectedUsers concurent dictionary
            List<string> garbage; // to be collected by the Garbage Collector
            ConnectedUsers.TryRemove(userName, out garbage);

            return base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessageToVfUser(string userName, string message)
        {
            // here maybe i will need a requestId too
            // string connectionId = userConnectionIds.FirstOrDefault(id => id.Contains(requestId));
            if (ConnectedUsers.TryGetValue(userName, out List<string> userConnectionIds))
            {
                foreach (string connectionId in userConnectionIds)
                {
                    await Clients.Client(connectionId).SendAsync("ReceiveCustomerLoginInformation", message);
                }
            }
        }
    }
}
