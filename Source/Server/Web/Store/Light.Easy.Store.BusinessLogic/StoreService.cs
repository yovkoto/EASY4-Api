using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Domain.Security;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Store.DataAccess.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Store.BusinessLogic
{
    public class StoreService : IStoreService
    {
        private readonly IBookingRepository bookingRepository;

        public StoreService(IBookingRepository bookingRepository) {
            this.bookingRepository = bookingRepository;
        }

        public async Task<OperationResponse> InitProcess(ProcessDTO process) {
            return null;
        }
    }
}
