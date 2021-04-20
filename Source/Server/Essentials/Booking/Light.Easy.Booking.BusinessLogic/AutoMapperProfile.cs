namespace Light.Easy.Booking.BusinessLogic
{
    using AutoMapper;
    using AutoMapper.Collection;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Models.DTO.Booking;
    using System.Collections.Generic;
    using System.Linq;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<ProcessDTO, Process>();

            this.CreateMap<OrderDTO, Order>()
                .ForMember(t => t.msisdn, s => s.MapFrom(d => d.config.msisdn))
                .ForMember(t => t.imei, s => s.MapFrom(d => d.config.imei))
                .ForMember(t => t.activationCode, s => s.MapFrom(d => d.config.activationCode))
                .ForMember(t => t.products, s => s.MapFrom<ICollection<Product>>((x, y, z) =>
                {
                    return (ICollection<Product>)x.products;
                }));

            //.BeforeMap((s, d) =>
            //{
            //    d.config = new OrderConfigDTO();
            //})
            //.ForMember(t => t.config.msisdn, s => s.MapFrom(d => d.msisdn))
            //.ForMember(t => t.config.imei, s => s.MapFrom(d => d.imei))
            //.ForMember(t => t.config.activationCode, s => s.MapFrom(d => d.activationCode));
            /*
            .BeforeMap((s, d) =>
            {
                s.products = d.products;
            });
            */
            /*
            .ForMember(t => t.products, s =>
            {
                s.Ignore();
                s.UseDestinationValue();
            });
            */

            this.CreateMap<CustomerDTO, Customer>();

            this.CreateMap<ContractDTO, Contract>();

            this.CreateMap<ProductDTO, Product>()
                .ForMember(t => t.hardwareId, s => s.MapFrom(d => d.hardware == null || d.hardware.Count == 0 ? null : d.hardware[0].id))
                .ForMember(t => t.productId, s => s.MapFrom(d => d.id))
                .ForMember(t => t.id, s => s.Ignore());

            this.CreateMap<ProductDTO, BookableProduct>()
                .ForMember(t => t.hardwareId, s => s.MapFrom(d => d.hardware == null || d.hardware.Count == 0 ? null : d.hardware[0].id))
                .ForMember(t => t.productId, s => s.MapFrom(d => d.id))
                .ForMember(t => t.bookableHardware, s => s.MapFrom(d => d.hardware == null ? null : d.hardware.Select(x => new Hardware() { hardwareId = x.id })))
                .ForMember(t => t.id, s => s.Ignore());

            this.CreateMap<ProductDTO, BookedProduct>()
                .ForMember(t => t.hardwareId, s => s.MapFrom(d => d.hardware == null || d.hardware.Count == 0 ? null : d.hardware[0].id))
                .ForMember(t => t.productId, s => s.MapFrom(d => d.id))
                .ForMember(t => t.options, s => s.MapFrom(d => d.options))
                .ForMember(t => t.id, s => s.Ignore());

            this.CreateMap<HardwareContractDTO, HardwareContract>()
                .ForMember(t => t.statusKey, s => s.MapFrom(d => d.statusKey.ToString()));

            this.CreateMap<BookableConditionDTO, BookableCondition>();

            this.CreateMap<OptionDTO, Option>()
                .ForMember(t => t.optionId, s => s.MapFrom(d => d.id))
                .ForMember(t => t.promotionContext, s => s.MapFrom(d => d.context))
                .ForMember(t => t.id, s => s.Ignore());

            this.CreateMap<MnpDTO, Mnp>();

            this.CreateMap<Light.Easy.Domain.Shared.Models.PaymentDTO, Domain.Payment>();

            // reverse
            this.CreateMap<Process, ProcessDTO>();

            this.CreateMap<Order, OrderDTO>()
                .AfterMap((s, t) =>
                {
                    t.config = new OrderConfigDTO()
                    {
                        msisdn = s.msisdn
                    };
                });

            this.CreateMap<Customer, CustomerDTO>();

            this.CreateMap<Contract, ContractDTO>();

            this.CreateMap<Document, DocumentDTO>();

            this.CreateMap<Product, ProductDTO>();

            this.CreateMap<BookableProduct, ProductDTO>();

            this.CreateMap<BookedProduct, ProductDTO>();

            this.CreateMap<Option, OptionDTO>();

            this.CreateMap<Mnp, MnpDTO>();
        }
    }
}
