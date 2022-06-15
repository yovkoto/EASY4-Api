namespace Light.Easy.Web.Log.Messaging
{
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Extensions;

    public class LogWebRequestConsumer : IConsumer<LogWebRequest>
    {
        private readonly IBus bus;
        private readonly ILogWebRequestRepository repository;
        private readonly ILogger logger;

        public LogWebRequestConsumer(IBus bus, ILogWebRequestRepository repository, ILogger<LogWebRequestConsumer> logger)
        {
            this.bus = bus;
            this.repository = repository;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<LogWebRequest> context)
        {
            this.logger.LogInformation($"Logger:WebRequest for {context.Message.Username}");
            this.logger.LogInformation($"MessageId: {context.MessageId}");
            try
            {
                await this.repository.Add(context.Message);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToDetailedString());
            }

            //return new object();
        }
    }
}
