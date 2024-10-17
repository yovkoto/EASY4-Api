namespace Light.Easy.Web.Log.Messaging
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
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
            this.logger.LogDebug($"Logger:WebRequest for {context.Message.Username}");

            this.logger.LogDebug($"MessageId: {context.MessageId}");

            try
            {
                this.logger.LogInformation(
                    "{Container}, {Method}, {Url}, {Request}, {Response}, {HttpCode}",
                    context.Message.Container, context.Message.Method, context.Message.Url, context.Message.Request, context.Message.Response, context.Message.HttpCode);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToDetailedString());
            }

            return Task.CompletedTask;
        }
    }
}
