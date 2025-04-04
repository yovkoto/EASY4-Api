namespace Light.Easy.Web.Support.Domain.Config
{
    using System;
    using Microsoft.Extensions.Configuration;

    public class ConfigHelper
    {
        private static readonly IConfigurationRoot Configuration;

        static ConfigHelper()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();
        }

        public ConfigHelper()
        { }

        public static string GetApiBaseUrl()
        {
            return Configuration["TransactionManager:Connection:ApiBaseUrl"] ?? throw new Exception("Api url is not configured");
        }

        public static string GetApiAuthToken()
        {
            return Configuration["TransactionManager:Auth:Token"] ?? throw new Exception("Auth token is not configured");
        }
    }
}
