namespace Light.Easy.Web.IO.BusinessLogic
{
    using System;
    using Light.Easy.Web.IO.Abstractions.Services;
    using Light.Easy.Web.IO.Domain.Config;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    internal class SmsFacade : ISmsFacade
    {
        private readonly IOptionsMonitor<SmppSettings> options;
        private readonly IServiceProvider provider;
        private ISmsService service;

        public SmsFacade(IOptionsMonitor<SmppSettings> options, IServiceProvider provider)
        {
            this.options = options;
            this.provider = provider;

            this.options.OnChange(this.CreateSmsService);
        }

        public ISmsService Service => this.service;

        private void CreateSmsService(SmppSettings currentOptions)
        {
            if (currentOptions.ServerType == ESmsServerType.AwsSNS)
            {
                ILogger<SmsServiceAwsSns> logger = this.provider.GetRequiredService<ILogger<SmsServiceAwsSns>>();
                this.service = new SmsServiceAwsSns(currentOptions, logger);
            }
            else if (currentOptions.ServerType == ESmsServerType.VfSmsc)
            {
                ILogger<SmsService> logger = this.provider.GetRequiredService<ILogger<SmsService>>();
                this.service = new SmsService(currentOptions, logger);
            }
            else
            {
                throw new NotImplementedException("Sms ServerType not implemented.");
            }
        }
    }
}
