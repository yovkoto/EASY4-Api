namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Messaging.Abstractions;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public class OrderHistoryConsumer : IConsumer<IOrderHistoryRequestResponse>
    {
        private readonly ILogger logger;
        private readonly IBookingService bookingService;

        public OrderHistoryConsumer(
            IBookingService bookingService,
            ILogger<OrderHistoryConsumer> logger)
        {
            this.logger = logger;
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<IOrderHistoryRequestResponse> context)
        {
            try
            {
                var orderHistory = await this.bookingService.AddOrderHistoryAsync(context.Message.OrderHistory);

                await context.RespondAsync<IOrderHistoryRequestResponse>(new
                {
                    OrderHistory = orderHistory,
                });
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Unable to add order history");
                throw;
            }
        }
    }
}
