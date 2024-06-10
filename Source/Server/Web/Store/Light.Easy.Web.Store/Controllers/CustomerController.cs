namespace Light.Easy.Web.Store.Controllers
{
    using System.Threading.Tasks;
    using AutoMapper;
    using DemoData.OLD;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Mvc;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;

    public class CustomerController : EasyBaseController
    {
        private readonly IBus publisher;
        private readonly IMapper mapper;
        private readonly IBookingService bookingService;

        public CustomerController(
            IBus publisher,
            IMapper mapper,
            IBookingService bookingService)
        {
            this.publisher = publisher;
            this.mapper = mapper;
            this.bookingService = bookingService;
        }

        [HttpGet("[action]")]
        public Task<OperationResponse> Login()
        {
            var o = DemoOrder.OteloBntProcess;
            var oo = this.mapper.Map<Process>(o);
            this.bookingService.Auto(o);

            o = DemoOrder.OteloExistingProcess;
            oo = this.mapper.Map<Process>(o);
            this.bookingService.Auto(o);

            o = DemoOrder.OteloBntMnpProcess;
            oo = this.mapper.Map<Process>(o);

            this.bookingService.Auto(o);

            return Task.FromResult<OperationResponse>(null);
        }
    }
}