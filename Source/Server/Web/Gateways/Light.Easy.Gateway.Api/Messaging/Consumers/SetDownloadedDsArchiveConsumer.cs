namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using MassTransit;
    using System.Threading.Tasks;

    public class SetDownloadedDsArchiveConsumer : IConsumer<SetDigitalSignArchiveDownloadedRequest>
    {
        private readonly IBookingService bookingService;

        public SetDownloadedDsArchiveConsumer(IBookingService bookingService)
        {
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<SetDigitalSignArchiveDownloadedRequest> context)
        {
            await this.bookingService.UpdateDsArchiveDownloadedInfo(context.Message.OrderId, context.Message.Downloaded);
            await context.RespondAsync(new SetDigitalSignArchiveDownloadedRequest { });
        }
    }
}
