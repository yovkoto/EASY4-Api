namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Booking.Domain.Filter;
    using MassTransit;
    using System.Threading.Tasks;

    public class AddDigitalSignSkipReason : IConsumer<DigitalSignSkipReason>
    {
        private readonly IBookingService bookingService;

        public AddDigitalSignSkipReason(IBookingService bookingService)
        {
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<DigitalSignSkipReason> context)
        {
            var result = await this.bookingService.AutoSkipReason(context.Message);

            await context.RespondAsync(result);
        }
    }
}
