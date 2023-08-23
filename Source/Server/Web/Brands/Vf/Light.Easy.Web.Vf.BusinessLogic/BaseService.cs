namespace Light.Easy.Web.Vf.BusinessLogic
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Web.Vf.Domain.Model;
    using MassTransit;

    public class BaseService
    {
        protected readonly IBus bus;
        protected readonly ICache cache;
        protected readonly IBookingService bookingService;
        protected readonly IJournalService journalService;
        protected readonly IBrandApiService brandApiService;
        protected readonly AuthTokenRepository tokenRepository;
        protected DealerCache dealerCache;


    }
}
