using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Brand.Abstractions;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Web.Otelo.Domain.Model.Booking;
using Light.Easy.Web.Otelo.Domain.Response;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    //public class OteloBookingService
    //{
    //    private readonly IBrandApiService brandApiService;
    //    private readonly IBookingService bookingService;

    //    public OteloBookingService(IBrandApiService brandApiService,
    //        IBookingService bookingService) {
    //        this.brandApiService = brandApiService;
    //        this.bookingService = bookingService;
    //    }

    //    public async Task<OrderDTO> Initiate(OrderDTO order) {
    //        var o = await this.bookingService.GetOrderAsync(order.id);

    //        return this.brandApiService.Run<ActivationInitiateResponse, OrderInitiated>(this.PrepareRequest(new ActivationInitiateRequest(operation), token));
    //    }

    //    public async Task<OrderDTO> Confirm(OrderDTO order) {

    //    }
    //}
}
