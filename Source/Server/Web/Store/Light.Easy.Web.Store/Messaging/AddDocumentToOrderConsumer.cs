namespace Light.Easy.Web.Store.Messaging
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Messaging.Abstractions;
    using MassTransit;
    using System.Threading.Tasks;

    public class AddDocumentToOrderConsumer : IConsumer<IAddDocumentToOrder>
    {
        private readonly IBus bus;
        private readonly IBookingService bookingService;

        public AddDocumentToOrderConsumer(IBus bus,
            IBookingService bookingService)
        {
            this.bus = bus;
            this.bookingService = bookingService;
        }

        public Task Consume(ConsumeContext<IAddDocumentToOrder> context)
        {
            return Task.Run(() =>
            {
                this.bookingService.AddDocumentToOrder(context.Message);
            });
        }
    }
}
