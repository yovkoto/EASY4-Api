namespace WebTesterMvc.Messaging
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Messaging.Delivery;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;
    using WebTesterMvc.Hubs;

    //public class PortfolioDeliveryConsumer : IConsumer<IPortfolioDelivery>
    //{
    //    private readonly IBus bus;

    //    private readonly IHubContext<StoreHub> hubStore;

    //    public PortfolioDeliveryConsumer(
    //        IBus bus,
    //        IHubContext<StoreHub> hubStore)
    //    {
    //        this.bus = bus;
    //        this.hubStore = hubStore;
    //    }

    //    //public async Task Consume(ConsumeContext<IPortfolioDelivery> context)
    //    //{
    //    //    await this.hubStore.Clients.All.SendAsync("ReceivePortfolio", context.Message.Result);
    //    //}
    //}
}
