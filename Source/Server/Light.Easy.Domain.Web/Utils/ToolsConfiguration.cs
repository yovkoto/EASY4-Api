namespace Light.Easy.Domain.Web.Utils
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.Domain.Common.Configuration;
    using Sentry;
    using Microsoft.Extensions.Hosting;
    using Microsoft.AspNetCore.Builder;

    public static class ToolsConfiguration
    {
        public static readonly string SentryKey = "sentry";

        private static List<ConfigTool> tools = new List<ConfigTool>();

        public static bool UseSentry { get; private set; }

        public static ConfigTool Sentry
        {
            get
            {
                var t = ToolsConfiguration.tools.Where(x => x.Id == ToolsConfiguration.SentryKey).FirstOrDefault();

                return t ?? new ConfigTool();
            }
        }

        //public static void ConfigureTools(this HostBuilderContext webHostBuilder)
        //{
        //    ToolsConfiguration.config = webHostBuilder.Configuration;

        //    try
        //    {
        //        ToolsConfiguration.tools = ToolsConfiguration.config.GetSection(Common.Constants.ConfigKeys.Tools).Get<List<ConfigTool>>();
        //    }
        //    catch { }
        //}

        public static IWebHostBuilder ConfigureTools(this IWebHostBuilder webHostBuilder, IConfigurationBuilder config)
        {
            webHostBuilder.ConfigureAppConfiguration((context, conf) =>
            {
                try
                {
                    //ToolsConfiguration.tools = config.Build().GetSection(Common.Constants.ConfigKeys.Tools).Get<List<ConfigTool>>();
                }
                catch { }

                return;

                webHostBuilder.UseSentry(o =>
                {
                    o.Dsn = ToolsConfiguration.Sentry.Dsn;

                    o.Debug = true;

                    // We recommend adjusting this value in production.
                    o.TracesSampleRate = 1.0;
                });
            });

            return webHostBuilder;
        }
    }
}
