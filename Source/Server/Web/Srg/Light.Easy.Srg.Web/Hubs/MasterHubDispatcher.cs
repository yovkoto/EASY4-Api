using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace Light.Easy.Srg.Web.Hubs
{
    public static class MasterHubDispatcher
    {
        private static Dictionary<Type, object> wrappers = new Dictionary<Type, object>();
        public static PeshoHubWrapper Pesho => GetWrapper<PeshoHub, PeshoHubWrapper>();
        public static GoshoHubWrapper Gosho => GetWrapper<GoshoHub, GoshoHubWrapper>();

        private static THubWrapper GetWrapper<THub, THubWrapper>()
        {
            return (THubWrapper)GetWrapper(typeof(THub));
        }

        public static IHubWrapper GetWrapper(Type hubType)
        {
            return (IHubWrapper)wrappers[hubType];
        }

        public static void Register<THub, THubWrapper>(ApplicationBuilder app, string url)
            where THub : Hub
        {
            //app.MapHub<THub>(url);

            var wrapper = app.ApplicationServices.GetService<THubWrapper>();

            wrappers.Add(typeof(THub), wrapper);
        }
    }
}
