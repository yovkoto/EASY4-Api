namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.SignalR;

    public class BaseHub : Hub
    {

        public override async Task OnConnectedAsync()
        {
            UserInfo userInfo = new UserInfo
            {
                ConnectionId = ConnectionId(),
                Username = Username(),
                WindowId = WindowId()
            };

            UserHandler.AddOrUpdateUser(userInfo);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            string username = Username();
            string windowId = WindowId();

            UserHandler.RemoveUser(username, windowId);
            await base.OnDisconnectedAsync(exception);
        }

        protected async Task SendMessageToSpecificUser(string username, string windowId, string message, string method)
        {
            var user = UserHandler.GetUser(username, windowId);
            if (user != null)
                await Clients.Client(user.ConnectionId).SendAsync(method, message);
        }

        public string ConnectionId() => this.Context.ConnectionId;

        public string Username() => Context.User?.Identity?.Name;

        protected string WindowId()
        {
            HttpContext httpContext = Context.GetHttpContext();
            return httpContext.Request.Query["windowId"].ToString();
        }
    }
}
