using AutoMapper;
using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Booking.Domain;
using Light.Easy.Domain.Messaging.Abstractions;
using Light.Easy.Domain.Security;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Booking.BusinessLogic
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository bookingReposiotry;
        private readonly IOrderRepository orderReposiotry;
        private readonly IMapper mapper;

        public BookingService(IBookingRepository bookingReposiotry,
            IOrderRepository orderReposiotry,
            IMapper mapper)
        {
            this.bookingReposiotry = bookingReposiotry;
            this.orderReposiotry = orderReposiotry;
            this.mapper = mapper;
        }

        public ProcessDTO Auto(ProcessDTO process) {
            var p = Light.Easy.Domain.Services.Mapping.MappingProfile.MapperInstance.Map<Process>(process);

            this.bookingReposiotry.Add(p);

            return process;
        }

        public OrderDTO AddDocumentToOrder(IAddDocumentToOrder model) 
        {
            return mapper.Map<OrderDTO>(this.orderReposiotry.AddDocument(model.orderId, model.document));
        }
    }
}
