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
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Store.Consumers.Listener;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Linq;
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

        [HttpGet]
        [Route("{action}")]
        public async Task<OperationResponse> Start() {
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

        [HttpPost]
        public async Task<OrderDTO> AddDocument(OperationContext context) {
            return this.bookingService.AddDocumentToOrder(context.model as IAddDocumentToOrder);
        }
    }
}