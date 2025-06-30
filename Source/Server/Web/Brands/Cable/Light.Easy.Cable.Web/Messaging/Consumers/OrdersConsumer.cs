namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class OrdersConsumer : IConsumer<IOrdersRequest>
    {
        private readonly IBookingService bookingService;
        private readonly ICableService cableService;
        private readonly ILogger logger;

        public OrdersConsumer(
            ICableService cableService,
            IBookingService bookingService,
            ILogger<OrdersConsumer> logger)
        {
            this.cableService = cableService;
            this.bookingService = bookingService;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<IOrdersRequest> context)
        {
            var contextPrincipal = EasyPrincipal.FromToken(context.Message.OperationContext.Data.Authorization);
        }
    }
}
