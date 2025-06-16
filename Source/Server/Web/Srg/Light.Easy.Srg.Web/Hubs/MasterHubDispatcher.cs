using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace Light.Easy.Srg.Web.Hubs
{
    public static class MasterHubDispatcher
    {
        private static Dictionary<Type, object> wrappers = new Dictionary<Type, object>();
        private static Dictionary<string, HubInfo> hubInfos = new Dictionary<string, HubInfo>();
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

        private static void DefineHub<THub, THubWrapper>(string url)
            where THub : Hub
        {
            var hubType = typeof(THub);
            var wrapperType = typeof(THubWrapper);

            var info = new HubInfo()
            {
                Url = url,
                HubType = hubType,
                HubWrapperType = wrapperType
            };

            hubInfos.Add(url, info);
        }

        private static void DefineHubs()
        {
            DefineHub<PeshoHub, PeshoHubWrapper>("/peshoHub");
            DefineHub<GoshoHub, GoshoHubWrapper>("/goshoHub");
        }

        public static void OnConfigure(IApplicationBuilder app)
        {
            var mapHubMethodInfo =
                                    typeof(HubEndpointRouteBuilderExtensions)
                                    .GetMethod(
                                                    nameof(HubEndpointRouteBuilderExtensions.MapHub),
                                                    [typeof(IEndpointRouteBuilder), typeof(string)]
                                              );

            app.UseEndpoints(x =>
            {
                foreach (var pair in hubInfos)
                {
                    var info = pair.Value;

                    var url = info.Url;
                    var hubType = info.HubType;
                    var wrapperType = info.HubWrapperType;

                    //Get the hub wrapper instance
                    var singleton = app.ApplicationServices.GetService(wrapperType);
                    wrappers.Add(hubType, singleton);

                    //There's currently no non-generic overload for the MapHub method,
                    //So the sane way to just use the hub type from the map atm is not an option.
                    //Maybe at some point Microsoft will add one, in which case, 
                    //instead of reflection, use
                    //
                    //x.MapHub(hubType, url)
                    //
                    //or whatever the syntax they come up with.

                    mapHubMethodInfo.MakeGenericMethod(hubType).Invoke(x, [x, url]);
                };
            });
        }

        public static void OnConfigureServices(IServiceCollection services)
        {
            services.AddSignalR();

            foreach (var pair in hubInfos)
            {
                var wrapperType = pair.Value.HubWrapperType;
                services.AddSingleton(wrapperType);
            };

            DefineHubs();
        }
    }
}
