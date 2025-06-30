namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain.Filter;
    using MassTransit;
    using System.Threading.Tasks;

    public class FilterDsArchiveConsumer : IConsumer<DigitalSignArchiveFilterCriteria>
    {
        private readonly IBookingService bookingService;

        public FilterDsArchiveConsumer(IBookingService bookingService)
        {
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<DigitalSignArchiveFilterCriteria> context)
        {
            var result = await this.bookingService.FilterDsArchive(context.Message);
            await context.RespondAsync(result);
        }
    }
}
