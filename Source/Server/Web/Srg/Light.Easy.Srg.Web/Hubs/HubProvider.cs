using Light.Easy.Srg.Web.Hubs.Availability;
using Light.Easy.Srg.Web.Hubs.Base;
using Light.Easy.Srg.Web.Hubs.Gosho;
using Light.Easy.Srg.Web.Hubs.Senders;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace Light.Easy.Srg.Web.Hubs
{
    public static class HubProvider
    {
        private static Dictionary<string, HubInfo> hubInfos = new Dictionary<string, HubInfo>();
        private static Dictionary<Type, object> hubListenersToSenders = new Dictionary<Type, object>();
        public static AvailabilityHubSender AvailabillitySender => GetSender<AvailabilityHubListener, AvailabilityHubSender>();
        public static GoshoHubSender GoshoSender => GetSender<GoshoHubListener, GoshoHubSender>();

        private static THubSender GetSender<THubListener, THubSender>()
        {
            return (THubSender)GetSender(typeof(THubListener));
        }

        public static IHubSender GetSender(Type hubListenerType)
        {
            return (IHubSender)hubListenersToSenders[hubListenerType];
        }

        private static void DefineHub<THubListener, THubSender>(string url)
            where THubListener : Hub
        {
            var hubType = typeof(THubListener);
            var wrapperType = typeof(THubSender);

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
            DefineHub<AvailabilityHubListener, AvailabilityHubSender>("/availabilityHub");
            DefineHub<GoshoHubListener, GoshoHubSender>("/goshoHub");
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
                    hubListenersToSenders.Add(hubType, singleton);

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
            DefineHubs();

            services.AddSignalR();

            foreach (var pair in hubInfos)
            {
                var wrapperType = pair.Value.HubWrapperType;
                services.AddSingleton(wrapperType);
            };
        }
    }
}
