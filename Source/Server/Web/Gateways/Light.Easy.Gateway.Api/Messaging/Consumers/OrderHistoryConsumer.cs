namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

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
                var message = context.Message;
                var ktmToken = message.KTMToken;

                if (string.IsNullOrWhiteSpace(ktmToken))
                {
                    var payloadDump = JsonConvert.SerializeObject(message);
                    this.logger.LogError($"Order History Consumer: Missing KTM token in payload: {payloadDump}");

                    ktmToken = EasyPrincipal.GetTokenValueForSystemPrincipal();
                }

                var orderHistory = await this.bookingService.AddOrderHistoryAsync(message.OrderHistory, ktmToken);

                await context.RespondAsync<IOrderHistoryRequestResponse>(new
                {
                    OrderHistory = orderHistory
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
