namespace Light.Easy.Web.Support.Domain.Config
{
    using System;
    using Microsoft.Extensions.Options;

    public class ConfigHelper
    {
        private readonly TransactionManagerSettings settings;

        //Kickstart the app, TODO: DI of the config section.
        public ConfigHelper(/*IOptions<TransactionManagerSettings> settings*/)
        {
            //this.settings = settings.Value;
            this.settings = new TransactionManagerSettings();
        }

        public string GetApiBaseUrl()
        {
            //Kickstart the app, TODO: DI of the config section.
            return "https://easy4-ms.tradelight.net";
            return this.settings.ApiBaseUrl ?? throw new Exception("API URL is not configured");
        }
    }
}
