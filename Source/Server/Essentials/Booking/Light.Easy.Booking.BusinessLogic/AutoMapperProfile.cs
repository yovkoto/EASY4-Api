namespace Light.Easy.Booking.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Common.Enums;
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
                .ForMember(t => t.Msisdn, s => s.MapFrom(d => d.Config.Msisdn))
                .ForMember(t => t.Imei, s => s.MapFrom(d => d.Config.Imei))
                .ForMember(t => t.ActivationCode, s => s.MapFrom(d => d.Config.ActivationCode))
                .ForMember(t => t.PortationTypeId, s => s.MapFrom(d => d.PortingType))
                .ForMember(t => t.PortationNumberTypeId, s => s.MapFrom(d => d.PortingNumberType))
                .ForMember(t => t.Products, s => s.MapFrom<ICollection<Product>>((x, y, z) =>
                {
                    return (ICollection<Product>)x.Products;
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

            //this.CreateMap<CustomerDTO, Customer>();
            this.CreateMap<Customer, CustomerDTO>()
              .ForMember(
                  dest => dest.Address,
                  opt => opt.MapFrom(
                  src => new Light.Easy.Domain.Shared.Models.Address
                  {
                      City = src.City,
                      Zip = src.Zip,
                      Nr = src.Nr,
                      Street = src.Street
                      // District = src.Nre
                  }));

            this.CreateMap<ContractDTO, Contract>();

            this.CreateMap<ProductDTO, Product>()
                .ForMember(t => t.HardwareId, s => s.MapFrom(d => d.Hardware == null || d.Hardware.Count == 0 ? null : d.Hardware[0].Id))
                .ForMember(t => t.ProductId, s => s.MapFrom(d => d.Id))
                .ForMember(t => t.Id, s => s.Ignore());

            this.CreateMap<ProductDTO, BookableProduct>()
                .ForMember(t => t.HardwareId, s => s.MapFrom(d => d.Hardware == null || d.Hardware.Count == 0 ? null : d.Hardware[0].Id))
                .ForMember(t => t.ProductId, s => s.MapFrom(d => d.Id))
                .ForMember(t => t.BookableHardware, s => s.MapFrom(d => d.Hardware == null ? null : d.Hardware.Select(x => new Hardware() { HardwareId = x.Id })))
                .ForMember(t => t.Id, s => s.Ignore());

            this.CreateMap<ProductDTO, BookedProduct>()
                .ForMember(t => t.HardwareId, s => s.MapFrom(d => d.Hardware == null || d.Hardware.Count == 0 ? null : d.Hardware[0].Id))
                .ForMember(t => t.ProductId, s => s.MapFrom(d => d.Id))
                .ForMember(t => t.Options, s => s.MapFrom(d => d.Options))
                .ForMember(t => t.Id, s => s.Ignore());

            this.CreateMap<HardwareContractDTO, HardwareContract>()
                .ForMember(t => t.StatusKey, s => s.MapFrom(d => d.StatusKey.ToString()));

            this.CreateMap<BookableConditionDTO, BookableCondition>();

            this.CreateMap<OptionDTO, Option>()
                .ForMember(t => t.OptionId, s => s.MapFrom(d => d.Id))
                .ForMember(t => t.PromotionContext, s => s.MapFrom(d => d.Context))
                .ForMember(t => t.Id, s => s.Ignore());

            this.CreateMap<OrderConfigDTO, OrderConfig>()
                .AfterMap((s, d) =>
                {
                    if (s.DifferentCustomer == true)
                    {
                        d.Firstname = s.Customer.Firstname;
                        d.Surname = s.Customer.Surname;
                        d.SalutationId = (int)s.Customer.Salutation;
                        d.Birthday = s.Customer.Birthday;
                    }
                });

            this.CreateMap<Light.Easy.Domain.Shared.Models.PaymentDTO, Domain.Payment>();

            // reverse
            this.CreateMap<Process, ProcessDTO>();

            this.CreateMap<Order, OrderDTO>()
                .AfterMap((s, t) =>
                {
                    t.Config = new OrderConfigDTO()
                    {
                        Msisdn = s.Msisdn
                    };
                });

            this.CreateMap<CustomerDTO, Customer>()
               .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
               .ForMember(dest => dest.Nr, opt => opt.MapFrom(src => src.Address.Nr))
               .ForMember(dest => dest.Zip, opt => opt.MapFrom(src => src.Address.Zip))
               .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            //this.CreateMap<Customer, CustomerDTO>();

            this.CreateMap<Contract, ContractDTO>();

            this.CreateMap<Document, DocumentDTO>();

            this.CreateMap<Product, ProductDTO>();

            this.CreateMap<BookableProduct, ProductDTO>();

            this.CreateMap<BookedProduct, ProductDTO>();

            this.CreateMap<Option, OptionDTO>();

            this.CreateMap<OrderConfig, OrderConfigDTO>()
                .AfterMap((s, d) =>
                {
                    if (s.DifferentCustomer == true)
                    {
                        d.Customer = new CustomerDTO()
                        {
                            Firstname = s.Firstname,
                            Surname = s.Surname,
                            Salutation = (ESalutation)s.SalutationId,
                            Birthday = s.Birthday
                        };
                    }
                });

            this.CreateMap<HardwareContract, HardwareContractDTO>()
                .ForMember(t => t.StatusKey, s => s.MapFrom(d => System.Enum.Parse(typeof(EHardwareContractStatus), d.StatusKey)));
        }
    }
}
