namespace Light.Easy.Web.Support.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Abstractions;

    public class TmDataService : ITmDataService
    {
        private readonly IBookingService bookingService;

        public TmDataService(
            IBookingService bookingService)
        {
            this.bookingService = bookingService;
        }

        public async Task<OrderDTO> GetOrder(Guid id) => await this.bookingService.GetOrderAsync(id);
    }
}
