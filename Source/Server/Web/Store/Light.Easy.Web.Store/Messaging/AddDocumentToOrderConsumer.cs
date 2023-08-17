namespace Light.Easy.Web.Store.Messaging
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Messaging.Abstractions;
    using MassTransit;

    public class AddDocumentToOrderConsumer : IConsumer<IAddDocumentToOrder>
    {
        private readonly IBus bus;
        private readonly IBookingService bookingService;

        public AddDocumentToOrderConsumer(
            IBus bus,
            IBookingService bookingService)
        {
            this.bus = bus;
            this.bookingService = bookingService;
        }

        public Task Consume(ConsumeContext<IAddDocumentToOrder> context)
        {
            return this.bookingService.AddDocumentToOrderAsync(context.Message);
        }
    }
}
