namespace Light.Easy.Web.Log.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AutoMapper;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Models;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    public class MonitoringConsumer : IConsumer<MonitoringModel>
    {
        private readonly IMonitoringService monitoringService;
        private readonly ILogger logger;

        public MonitoringConsumer(IMonitoringService monitoringService, ILogger<MonitoringConsumer> logger)
        {
            this.monitoringService = monitoringService;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<MonitoringModel> context)
        {
            try
            {
                this.logger.LogInformation($"Logger:MonitoringModel for {context.Message.Username}");

                await this.monitoringService.Log(context.Message);

            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToDetailedString());
                this.logger.LogError(JsonConvert.SerializeObject(context.Message));
            }
        }

        public static string FromConsumerContext(ConsumeContext context)
        {
            return context.Headers.Get<string>(Constants.Security.Token);
        }
    }
}
