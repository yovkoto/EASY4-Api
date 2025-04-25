namespace Light.Easy.Web.Support.Domain.Config
{
    using System;
    using Light.Easy.Domain.Common.Context;

    public class ConfigHelper
    {
        private static readonly object lockObj = new object();
        private static string apiBaseUrl = null;

        public static string ApiBaseUrl
        {
            get
            {
                if (apiBaseUrl == null)
                {
                    lock (lockObj)
                    {
                        if (apiBaseUrl == null)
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

                            apiBaseUrl = url;
                        }
                    }
                }

                return apiBaseUrl;
            }
        }
    }
}
