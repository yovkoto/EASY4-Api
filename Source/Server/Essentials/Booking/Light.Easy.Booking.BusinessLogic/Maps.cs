using AutoMapper;
using Light.Easy.Booking.Domain;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Booking.BusinessLogic
{
    public class Maps : Profile
    {
        public Maps()
        {
            this.CreateMap<ProcessDTO, Process>();

            this.CreateMap<OrderDTO, Order>()
                .ForMember(t => t.msisdn, s => s.MapFrom(d => d.config.msisdn))
                .ForMember(t => t.imei, s => s.MapFrom(d => d.config.imei))
                .ForMember(t => t.activationCode, s => s.MapFrom(d => d.config.activationCode));

            this.CreateMap<CustomerDTO, Customer>();
        }
    }
}
