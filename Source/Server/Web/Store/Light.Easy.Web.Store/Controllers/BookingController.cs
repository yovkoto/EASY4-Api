namespace Light.Easy.Web.Store.Controllers
{
    using AutoMapper;
    using DemoData;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Messaging;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class BookingController : EasyBaseController
    {
        private readonly IBus publisher;
        private readonly IMapper mapper;
        private readonly IBookingService bookingService;

        public BookingController(IBus publisher,
            IMapper mapper,
            IBookingService bookingService)
        {
            this.publisher = publisher;
            this.mapper = mapper;
            this.bookingService = bookingService;
        }

        [HttpGet("[action]")]
        public Task<OperationResponse> Start()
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

            return null;
        }

        [HttpPost]
        public async Task<IActionResult> Index()
        {
            var r = await PortfolioBusRequest.Start(this.publisher, new EasyMicroserviceOperation(this.User));

            return Ok(r);
        }

        //[HttpPost("{action}")]
        //public OrderDTO AddDocument(OperationContext context)
        //{
        //    return this.bookingService.AddDocumentToOrderAsync(context.model as IAddDocumentToOrder);
        //}
    }
}