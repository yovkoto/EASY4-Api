using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Domain.Messaging.Abstractions;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Web.Store.Messaging
{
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
