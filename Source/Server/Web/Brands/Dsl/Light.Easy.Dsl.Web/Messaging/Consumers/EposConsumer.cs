namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using MassTransit;

    public class EposConsumer : IConsumer<IEposResponse>
    {
        public EposConsumer(ICache cache)
        {
            this.Cache = new EposCache(cache);
        }

        protected EposCache Cache { get; private set; }

        public Task Consume(ConsumeContext<IEposResponse> context)
        {
            throw new System.NotImplementedException();
        }
    }
}
