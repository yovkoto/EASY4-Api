namespace Light.Easy.Web.Otelo.Messaging
{
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Shared.Context;
    using MassTransit;
    using System.Threading.Tasks;

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequest>
    {
        public PortfolioRequestConsumer() { }

        public Task Consume(ConsumeContext<PortfolioRequest> context)
        {
            System.Diagnostics.Trace.WriteLine("consume portfolio for : " + ContainerContext.Current.Configuration.AppKey);
            return null;
        }
    }
}
