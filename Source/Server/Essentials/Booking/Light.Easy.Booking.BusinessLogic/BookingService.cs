using AutoMapper;
using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Booking.Domain;
using Light.Easy.Domain.Security;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Booking.BusinessLogic
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository bookingReposiotry;
        private readonly IMapper mapper;

        public BookingService(IBookingRepository bookingReposiotry,
            IMapper mapper)
        {
            this.bookingReposiotry = bookingReposiotry;
            this.mapper = mapper;
        }

        public ProcessDTO Auto(ProcessDTO process) {
            var p = mapper.Map<Process>(process);
            this.bookingReposiotry.Add(p);

            return process;
        }
    }
}
