namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    public class BaseHub<T> : Hub, IBaseHub<T>
        where T : Hub
    {
        protected readonly IServiceProvider services;

        private readonly ILogger<T> logger;

        private readonly IServiceScopeFactory resolver;

        IHubClients IHubContext<T>.Clients => (IHubClients)this.Clients;

        public BaseHub(
            IServiceProvider services,
            ILogger<T> logger,
            IServiceScopeFactory resolver)
        {
            this.services = services;

            this.logger = logger;

            this.resolver = resolver;

            if (OperationContext.HubBridge == null)
            {
                OperationContext.HubBridge = (h, d) =>
                {
                    //this.portalHub.Push(h,d);
                    //Bridge(h,d);
                    this.Push(h, d).Wait();
                };
            }
        }

        //public static async Task Bridge(OperationHub hub, object data)
        //{
        //    var all = EasyStartupBase.Services.OfType<IBaseHub>();//.Where(x=>x.ServiceType == typeof(IBaseHub)).ToList();

        //    foreach (var a in all)
        //    {
        //        var aa = (PortalHub)a;

        //        if (aa != null && aa.GetId().ToString() == hub.HubName)
        //        {
        //            await aa.PushToWindow(hub.UserInfo.WindowId, hub.MethodName, data);
        //        }
        //    }
        //}

        public virtual object GetId() => string.Empty;

        public async Task Push(OperationHub hub, object data)
        {
            using (var scope = this.resolver.CreateScope())
            {
                var all = scope.ServiceProvider.GetServices<IHubContext<PortalHub>>();

                foreach (var a in all)
                {
                    await a.PushToAll(hub.MethodName, data);
                }
            }
        }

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
            var user = UserHandler.GetUser(username, windowId);

            if (user != null)
                await this.Clients.Client(user.ConnectionId).SendAsync(method, message);
        }

        public string ConnectionId() => this.Context.ConnectionId;

        public string Username() => this.Context.User?.Identity?.Name;

        public async Task PushToWindow(string windowId, string method, object message)
        {
            this.logger.LogDebug($"{System.Reflection.MethodBase.GetCurrentMethod().Name}: {windowId}/{method}");

            var user = UserHandler.GetUser(windowId);

            if (user != null)
            {
                await this.Clients.Client(user.ConnectionId).SendAsync(method, message);
            }
        }

        public async Task PushToAll(string method, object message)
        {
            this.logger.LogDebug($"{System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name}: {this.GetId()} = {method}");

            await this.Clients.All.SendAsync(method, message);
        }

        protected string WindowId()
        {
            HttpContext httpContext = this.Context.GetHttpContext();

            return httpContext.Request.Query[Constants.Properties.WindowId].ToString();
        }
    }

    public static class HubExtensions
    {
        public static async Task PushToAll<T>(this IHubContext<T> hub, string method, object message)
            where T : Hub, IBaseHub<T>
        {
            await hub.Clients.All.SendAsync(method, message);
        }

        public static async Task PushToWindow<T>(this IHubContext<T> hub, string windowId, string method, object message)
            where T : Hub, IBaseHub<T>
        {
            await hub.Clients.All.SendAsync(windowId, method, message);
        }
    }
}
