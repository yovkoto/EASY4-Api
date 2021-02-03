namespace Light.Easy.Web.Otelo.Messaging
{
    using Light.Easy.Domain.Messaging.Requests;
<<<<<<< HEAD
    using Light.Easy.Domain.Shared.Context;
=======
    using Light.Easy.Domain.Messaging.Requests.Brand;
    using Light.Easy.Store.DataAccess.Abstractions;
>>>>>>> 29cc605e94c4da19b1d2b90586f779450cea4f54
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
