namespace Light.Easy.Web.Support.Domain.Config
{
    using System;
    using Microsoft.Extensions.Options;

    public class ConfigHelper
    {
        private readonly TransactionManagerSettings settings;

        public ConfigHelper(IOptions<TransactionManagerSettings> settings)
        {
            this.settings = settings.Value;
        }

        public string GetApiBaseUrl()
        {
            return this.settings.ApiBaseUrl ?? throw new Exception("API URL is not configured");
        }
    }
}
