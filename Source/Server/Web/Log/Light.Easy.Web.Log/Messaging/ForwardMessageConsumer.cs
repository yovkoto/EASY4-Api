namespace Light.Easy.Web.Log.Messaging
{
    using AutoMapper;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Messages;
    using MassTransit;
    using System.Threading.Tasks;

    public class ForwardMessageConsumer : IConsumer<ForwardedBusMessage>
    {
        private readonly IBusMessageRepository busMessageRepository;
        private readonly IMapper mapper;

        public ForwardMessageConsumer(IBusMessageRepository busMessageRepository, IMapper mapper)
        {
            this.busMessageRepository = busMessageRepository;
            this.mapper = mapper;
        }

        public async Task Consume(ConsumeContext<ForwardedBusMessage> context)
        {
            await this.busMessageRepository.Add(this.mapper.Map<BusMessageEntity>(context.Message));
        }
    }
}
