namespace Light.Easy.Web.Store.Messaging
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Messaging.Abstractions;
    using MassTransit;
    using System.Threading.Tasks;

    public class AddDocumentToOrderConsumer : IConsumer<IAddDocumentToOrder>
    {
        private readonly IBookingService bookingService;

        public AddDocumentToOrderConsumer(IBookingService bookingService)
        {
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<IAddDocumentToOrder> context)
        {
            await this.bookingService.AddDocumentToOrderAsync(context.Message);
        }
    }
}
