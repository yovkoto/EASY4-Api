namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using System.Collections.Concurrent;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.SignalR;

    [Authorize]
    public abstract class PortalHub : Hub
    {
        private readonly UserHandler userHandler;

        protected PortalHub(UserHandler userHandler)
        {
            this.userHandler = userHandler;
        }

        public override async Task OnConnectedAsync()
        {
            UserInfo userInfo = new UserInfo
            {
                ConnectionId = ConnectionId(),
                Username = Username(),
                WindowId = WindowId()
            };

            userHandler.AddOrUpdateUser(userInfo);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            string username = Username();
            string windowId = WindowId();

            userHandler.RemoveUser(username, windowId);
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessageToSpecificUser(string username, string windowId, string message, string method)
        {
            var user = userHandler.GetUser(username, windowId);
            if (user != null)
                await Clients.Client(user.ConnectionId).SendAsync(method, message);
        }

        private string ConnectionId() => this.Context.ConnectionId;

        private string Username() => Context.User?.Identity?.Name;

        private string WindowId()
        {
            HttpContext httpContext = Context.GetHttpContext();
            return httpContext.Request.Query["windowId"].ToString();
        }
    }

    public class UserHandler
    {
        private readonly ConcurrentDictionary<(string Username, string WindowId), UserInfo> users = new ConcurrentDictionary<(string, string), UserInfo>();

        public void AddOrUpdateUser(UserInfo user)
        {
            var key = (user.Username, user.WindowId);
            users.AddOrUpdate(key, user, (k, oldValue) => user);
        }

        public UserInfo GetUser(string username, string windowId)
        {
            var key = (username, windowId);
            users.TryGetValue(key, out var user);
            return user;
        }

        public void RemoveUser(string username, string windowId)
        {
            var key = (username, windowId);
            users.TryRemove(key, out _);
        }
    }

    public class UserInfo
    {
        public string Username { get; set; }

        public string WindowId { get; set; }

        public string ConnectionId { get; set; }
    }
}
