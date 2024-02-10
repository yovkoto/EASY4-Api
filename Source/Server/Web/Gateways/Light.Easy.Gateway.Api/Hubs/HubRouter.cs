namespace Light.Easy.Gateway.Api.Hubs
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.AspNetCore.SignalR;
    using static Light.Easy.Domain.Common.Constants;

    /// <summary>
    /// Will handle all routing operations. 
    /// </summary>
    public class HubRouter : IHubRouter
    {
        private static readonly List<object> Hubs = new List<object>();

        public static async Task RouteAsync(OperationHub hub, object data)
        {
            var inner = HubRouter.Find(hub.HubName);

            if (inner == null)
            {
                throw new EasyException(ErrorCodes.Container.Gateway.HubNotRegistered);
            }

            await inner.PushToWindow(hub.WindowId.ToString(), hub.MethodName, data);
        }

        public static IEasyHub Find(string id) => HubRouter.Hubs
                .OfType<Hub>()
                .Select(x => (IEasyHub)x)
                .Where(x => x.GetId().ToString() == id)
                .FirstOrDefault();

        public static void Register(IEasyHub hub)
        {
            var inner = HubRouter.Find(hub.GetId().ToString());

            if (inner == null)
            {
                HubRouter.Hubs.Add(hub);
            }
        }

        public static async Task BroadcastAsync(OperationHub hub, object data)
        {
            var inner = HubRouter.Find(hub.HubName);

            if (inner == null)
            {
                throw new EasyException(ErrorCodes.Container.Gateway.HubNotRegistered);
            }

            await inner.PushToAll(hub.MethodName, data);
        }
    }
}
