using AutoMapper;
using Light.Easy.Booking.Domain;
using Light.Easy.Domain.Data.DTO;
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

            this.CreateMap<ContractDTO, Contract>();

            this.CreateMap<ProductDTO, Product>()
                .ForMember(t => t.hardwareId, s => s.MapFrom(d => d.hardware == null ? null : d.hardware[0].id));
            this.CreateMap<ProductDTO, BookableProduct>()
                .ForMember(t => t.hardwareId, s => s.MapFrom(d => d.hardware == null ? null : d.hardware[0].id));
            this.CreateMap<ProductDTO, BookedProduct>()
                .ForMember(t => t.hardwareId, s => s.MapFrom(d => d.hardware == null ? null : d.hardware[0].id));

            this.CreateMap<OptionDTO, Option>();

            this.CreateMap<Light.Easy.Domain.Shared.Models.Payment, Payment>();
        }
    }
}
