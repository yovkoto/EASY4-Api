namespace Light.Easy.Web.Log.Messaging
{
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Extensions;
    using Newtonsoft.Json;

    public class LogWebRequestConsumer : IConsumer<LogWebRequest>
    {
        private readonly ILogger logger;

        public LogWebRequestConsumer(ILogger<LogWebRequestConsumer> logger)
        {
            this.logger = logger;
        }

        public Task Consume(ConsumeContext<LogWebRequest> context)
        {
            this.logger.LogInformation($"Logger:WebRequest for {context.Message.Username}");
            this.logger.LogInformation($"MessageId: {context.MessageId}");
            try
            {
                this.logger.LogInformation(JsonConvert.SerializeObject(context.Message));
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToDetailedString());
            }

            return Task.CompletedTask;
        }
    }
}
