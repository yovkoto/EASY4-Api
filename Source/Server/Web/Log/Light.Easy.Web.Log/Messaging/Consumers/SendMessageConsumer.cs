namespace Light.Easy.Web.Log.Domain.Consumers
{
    using AutoMapper;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class SendMessageConsumer : IConsumer<ISendMessageLog>
    {
        private readonly ISendMessageLogRepository repository;
        private readonly ILogger logger;
        private readonly IMapper mapper;

        public SendMessageConsumer(ISendMessageLogRepository repository, ILogger<SendMessageConsumer> logger, IMapper mapper)
        {
            this.repository = repository;
            this.logger = logger;
            this.mapper = mapper;
        }

        public async Task Consume(ConsumeContext<ISendMessageLog> context)
        {
            logger.LogInformation(context.Message.MessageType.ToString() + " send.");
            await repository.Add(mapper.Map<SendMessageLogEntity>(context.Message));
        }
    }
}
