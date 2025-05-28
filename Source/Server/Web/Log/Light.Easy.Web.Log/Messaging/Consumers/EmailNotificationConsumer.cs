namespace Light.Easy.Web.Log.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain.Models;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    public class EmailNotificationConsumer : IConsumer<EmailNotificationModel>
    {
        private readonly IEmailNotificationService emailNotificationService;
        private readonly ILogger logger;

        public EmailNotificationConsumer(IEmailNotificationService emailNotificationService, ILogger<MonitoringConsumer> logger)
        {
            this.emailNotificationService = emailNotificationService;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<EmailNotificationModel> context)
        {
            try
            {
                this.logger.LogInformation($"Logger:EmailNotificationModel for {context.Message.Email}");

                await this.emailNotificationService.Log(context.Message);
            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToDetailedString());
                this.logger.LogError(JsonConvert.SerializeObject(context.Message));
            }
        }

    }
}
