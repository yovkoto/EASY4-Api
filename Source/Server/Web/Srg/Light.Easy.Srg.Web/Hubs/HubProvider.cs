namespace Light.Easy.Srg.Web.Hubs
{
    using Light.Easy.Srg.Domain.Classes.Config;
    using Light.Easy.Srg.Web.Hubs.Availability;
    using Light.Easy.Srg.Web.Hubs.Base;
    using Light.Easy.Srg.Web.Hubs.SRB;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.DependencyInjection;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    public static class HubProvider
    {
        private static int statisticsLogIntervalMiliseconds;

        private static Dictionary<string, HubInfo> hubInfos = new Dictionary<string, HubInfo>();
        private static Dictionary<Type, object> hubListenersToSenders = new Dictionary<Type, object>();
        public static AvailabilityHubSender AvailabillitySender => GetSender<AvailabilityHubListener, AvailabilityHubSender>();
        public static SRBHubSender SRBSender => GetSender<SRBHubListener, SRBHubSender>();

        public static SRGConfiguration Configuration { get; private set; }

        private static void DefineHub<THubListener, THubSender>(string url)
            where THubListener : Hub
        {
            var listenerType = typeof(THubListener);
            var senderType = typeof(THubSender);

            var info = new HubInfo()
            {
                Url = url,
                HubListenerType = listenerType,
                HubSenderType = senderType
            };

            hubInfos.Add(url, info);
        }

        private static void DefineHubs()
        {
            DefineHub<AvailabilityHubListener, AvailabilityHubSender>("/availabilityHub");
            DefineHub<SRBHubListener, SRBHubSender>("/srbHub");
        }

        private static void ForeachSender(Action<IHubSenderBase> action)
        {
            foreach (var pair in hubListenersToSenders)
            {
                var sender = (IHubSenderBase)pair.Value;
                action(sender);
            }
        }

        public static THubSender GetSender<THubListener, THubSender>()
        {
            return (THubSender)GetSender(typeof(THubListener));
        }

        public static IHubSenderBase GetSender(Type hubListenerType)
        {
            return (IHubSenderBase)hubListenersToSenders[hubListenerType];
        }

        public static IHubSender<TStatisticsTracker, TStatistics> GetSender<TStatisticsTracker, TStatistics>(Type hubListenerType)
            where TStatistics : StatisticsBase
            where TStatisticsTracker : StatisticsTrackerBase<TStatistics>
        {
            return (IHubSender<TStatisticsTracker, TStatistics>)hubListenersToSenders[hubListenerType];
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
                    var hubType = info.HubListenerType;
                    var wrapperType = info.HubSenderType;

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
                var wrapperType = pair.Value.HubSenderType;
                services.AddSingleton(wrapperType);
            };

            try
            {
                var jsonCFG = File.ReadAllText(Path.Combine("Data", "SRGConfig.json"));

                Configuration = JsonConvert.DeserializeObject<SRGConfiguration>(jsonCFG);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Didn't load config, will use default (all disabled)");
                Configuration = new SRGConfiguration();
            }

            statisticsLogIntervalMiliseconds = Configuration.StatisticsLogIntervalMinutes * 1000 * 60;

            Task.Run(() =>
            {
                while (true)
                {
                    Thread.Sleep(statisticsLogIntervalMiliseconds);
                    Serilog.Log.Information($"[SRG STATS] @ {DateTime.Now}:\r\n{JsonConvert.SerializeObject(RenderStatistics())}");
                }
            });
        }

        public static object RenderStatistics()
        {
            var result = new
            {
                AvlState = AvailabillitySender.RenderStatistics(new AvailabilityStatistics()),
                SRBState = SRBSender.RenderStatistics(new SRBStatistics())
            };

            return result;
        }

        public static void Purge()
        {
            ForeachSender((x) => x.Purge());
        }
    }
}
