namespace Light.Easy.Web.Support.Domain.Config
{
    using System;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;

    public class ConfigHelper
    {
        private static readonly object lockObj = new object();

        private static TransactionManagerConfiguration transactionManagerConfiguration = null;

        private static TransactionManagerConfiguration Configuration
        {
            get
            {
                if (transactionManagerConfiguration == null)
                {
                    lock (lockObj)
                    {
                        if (transactionManagerConfiguration == null)
                        {
                            transactionManagerConfiguration = ContainerContext.Current.Configuration.Global.TransactionManager;

                            if (transactionManagerConfiguration == null)
                            {
                                throw new NullReferenceException("Configuration section for Transaction Manager is missing.");
                            }
                        }
                    }
                }

                return transactionManagerConfiguration;
            }
        }

        public static string ApiBaseUrl => Configuration.ApiBaseUrl;

        public static bool BypassKTM => Configuration.BypassKTM;
    }
}
