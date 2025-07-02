namespace Light.Easy.Store.BusinessLogic
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.DataAccess.Abstractions;
    using System.Threading.Tasks;

    public class StoreService : IStoreService
    {
        private readonly IBookingRepository bookingRepository;

        public StoreService(IBookingRepository bookingRepository)
        {
            this.bookingRepository = bookingRepository;
        }

        public Task<OperationResponse> InitProcess(ProcessDTO process)
        {
            throw new System.NotImplementedException();
        }
    }
}
