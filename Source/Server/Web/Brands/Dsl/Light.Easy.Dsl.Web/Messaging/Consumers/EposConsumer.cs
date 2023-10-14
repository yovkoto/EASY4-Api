namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using MassTransit;

    public class EposConsumer : EposConsumerBase, IConsumer<IEposResponse>
    {
        public EposConsumer(ICache cache)
            : base(cache)
        {
        
        }

        public Task Consume(ConsumeContext<IEposResponse> context)
        {
            throw new System.NotImplementedException();
        }
    }
}
