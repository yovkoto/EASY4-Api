namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    public class BaseHub<T> : Hub, IBaseHub<T>
        where T : Hub
    {
        private readonly ILogger<T> logger;

        private readonly IServiceScopeFactory resolver;

        private readonly IHubContext<T> hubContext;

        protected BaseHub(
            ILogger<T> logger,
            IServiceScopeFactory resolver,
            IHubContext<T> hubContext)
        {
            this.logger = logger;

            this.resolver = resolver;

            this.hubContext = hubContext;

            OperationContext.HubBridge ??= (operationHub, data) =>
            {
                HubRouter.RouteAsync(operationHub, data).Wait();
            };

            HubRouter.Register(this);
        }

        IHubClients IHubContext<T>.Clients => (IHubClients)this.Clients;

        public virtual object GetId() => string.Empty;

        public override async Task OnConnectedAsync()
        {
            UserInfo userInfo = new UserInfo
            {
                ConnectionId = this.ConnectionId(),
                Username = this.Username(),
                WindowId = this.WindowId()
            };

            UserHandler.AddOrUpdateUser(userInfo);

            this.logger.LogDebug($"{System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name}: {this.GetId()} = {UserHandler.Count}");

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            string username = this.Username();
            string windowId = this.WindowId();

            UserHandler.RemoveUser(username, windowId);

            this.logger.LogDebug($"{System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name}: {this.GetId()} = {UserHandler.Count}");

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessageToSpecificUser(string username, string windowId, string message, string method)
        {
            UserInfo user = UserHandler.GetUser(username, windowId);
            if (user != null)
                await this.Clients.Client(user.ConnectionId).SendAsync(method, message);
        }

        public async Task PushToWindow(string windowId, string method, object message)
        {
            this.logger.LogDebug($"{System.Reflection.MethodBase.GetCurrentMethod().Name}: {windowId}/{method}");

            UserInfo user = UserHandler.GetUser(windowId);
            if (user != null)
            {
                await this.hubContext.Clients.Client(user.ConnectionId).SendAsync(method, message);
            }
        }

        public async Task PushToAll(string method, object message)
        {
            this.logger.LogDebug($"{System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name}: {this.GetId()} = {method}");

            await this.hubContext.Clients.All.SendAsync(method, message);
        }

        public string ConnectionId() => this.Context.ConnectionId;

        public string Username() => this.Context.User?.Identity?.Name;

        protected string WindowId()
        {
            HttpContext httpContext = this.Context.GetHttpContext();

            return httpContext.Request.Query[Constants.Properties.WindowId].ToString();
        }
    }
}
