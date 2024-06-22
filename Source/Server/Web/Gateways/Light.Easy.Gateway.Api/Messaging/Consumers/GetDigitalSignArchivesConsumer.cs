namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using MassTransit;
    using System.Threading.Tasks;

    public class GetDigitalSignArchivesConsumer : IConsumer<DigitalSignArchive>
    {
        private readonly IBookingService bookingService;

        public GetDigitalSignArchivesConsumer(IBookingService bookingService)
        {
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<DigitalSignArchive> context)
        {
            var data = await this.bookingService.GetDigitalSignArchives();
            await context.RespondAsync(data);
        }
    }
}
