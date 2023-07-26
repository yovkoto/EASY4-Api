namespace Light.Easy.Web.Log.Domain.Consumers
{
    using System.Threading.Tasks;
    using AutoMapper;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain.Messages;
    using MassTransit;

    public class SendMessageConsumer : IConsumer<ISendMessageLog>
    {
        private readonly ISendMessageLogRepository repository;
        private readonly IMapper mapper;

        public SendMessageConsumer(ISendMessageLogRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        public async Task Consume(ConsumeContext<ISendMessageLog> context)
        {
            var log = this.mapper.Map<SendMessageLogEntity>(context.Message);
            if (log.Subject == null)
            {
                log.Subject = string.Empty;
            }

            await this.repository.Add(log);
        }
    }
}
