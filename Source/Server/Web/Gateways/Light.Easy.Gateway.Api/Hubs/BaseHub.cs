namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.DependencyInjection;

    public abstract class BaseHub : Hub, IBaseHub
    {
        protected readonly IServiceProvider services;

        public BaseHub(IServiceProvider services)
        {
            this.services = services;

            if (OperationContext.HubBridge == null)
            {
                OperationContext.HubBridge = (h, d) =>
                {
                    this.Bridge(h, d);
                };
            }
        }

        public abstract object GetId();

        public void Bridge(OperationHub hub, object data)
        {
            using (var scope = this.services.CreateScope())
            {
                var all = scope.ServiceProvider.GetServices<IBaseHub>();

                foreach (var a in all)
                {
                    if (a.GetId().ToString() == hub.HubName)
                    {
                        a.PushToWindow(hub.UserInfo.WindowId, hub.MethodName, data);
                    }
                }
            }
        }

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

        public async Task SendMessageToSpecificUser(string username, string windowId, string message, string method)
        {
            var user = UserHandler.GetUser(username, windowId);

            if (user != null)
                await this.Clients.Client(user.ConnectionId).SendAsync(method, message);
        }

        public string ConnectionId() => this.Context.ConnectionId;

        public string Username() => this.Context.User?.Identity?.Name;

        protected string WindowId()
        {
            HttpContext httpContext = Context.GetHttpContext();
            return httpContext.Request.Query["windowId"].ToString();
        }

        public async Task PushToWindow(string windowId, string method, object message)
        {
            var user = UserHandler.GetUser(windowId);

            if (user != null)
            {
                await this.Clients.Client(user.ConnectionId).SendAsync(method, message);
            }
        }
    }
}
