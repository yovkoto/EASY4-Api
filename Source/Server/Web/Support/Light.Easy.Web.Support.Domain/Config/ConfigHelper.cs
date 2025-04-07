namespace Light.Easy.Web.Support.Domain.Config
{
    using System;
    using Light.Easy.Domain.Common.Context;

    public class ConfigHelper
    {
        public static string ApiBaseUrl { get; }

        static ConfigHelper()
        {
            var config = ContainerContext.Current.Configuration.Global.TransactionManager;

            if (config == null)
            {
                throw new NullReferenceException("Configuration section for Transaction Manager is missing.");
            }

            var url = config.ApiBaseUrl;
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new Exception("Api URL for Transaction Manager is not set in config.");
            }

            ApiBaseUrl = url;
        }

        public static string GetApiBaseUrl()
        {
            return ApiBaseUrl;
        }
    }
}
