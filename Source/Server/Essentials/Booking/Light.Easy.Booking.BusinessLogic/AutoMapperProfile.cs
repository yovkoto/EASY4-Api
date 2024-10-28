namespace Light.Easy.Booking.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using static Light.Easy.Domain.Common.Constants;

    public class OrderResolver : IValueResolver<ProcessDTO, Process, ICollection<Order>>
    {
        public ICollection<Order> Resolve(ProcessDTO source, Process destination, ICollection<Order> destMember, ResolutionContext context)
        {
            List<Order> res = new List<Order>();

            if (destMember != null)
            {
                foreach (var o in destMember)
                {
                    if (o.CanUpdate)
                    {
                        var oo = source.Orders.Where(x => x.Id == o.Id).FirstOrDefault();

                        if (oo != null)
                        {
                            var order = MappingProfile.MapperInstance.Map<OrderDTO, Order>(oo, o);

                            res.Add(order);
                        }
                    }
                }

                foreach (var o in destMember)
                {
                    var oo = source.Orders.Where(x => x.Id == o.Id).FirstOrDefault();

                    if (oo == null && o.CanUpdate)
                    {
                        o.Dirty |= EDirty.deleted;
                    }
                }
            }
            else
            {
                res = MappingProfile.MapperInstance.Map<List<Order>>(source.Orders);
            }

            // 2024-01-01 sm: ensure each one has Key
            // 2024-05-27 sm: is needed because one can switch orders in UI e.g. delte one and add another.
            foreach (var o in res)
            {
                // 2024-05-27 sm: and ensure it is not giuid or bullshit but represents.
                if (string.IsNullOrEmpty(o.Key) || !EposContractCache.TryParse(o.Key, out _))
                {
                    int i = 0;

                    while (i < 100)
                    {
                        var key = EposContractId.GetOrderId(System.DateTime.Now, destination.Creator, i);

                        // key not present in the order list => so assign and continue.
                        if (!res.Select(x => x.Key).ToList().Contains(key))
                        {
                            o.Key = key;

                            // exit the while
                            break;
                        }

                        i++;
                    }

                    if (string.IsNullOrEmpty(o.Key))
                    {
                        throw new EasyException(ErrorCodes.Booking.OrderKeyIndexError);
                    }
                }
            }

            return (ICollection<Order>)res;
        }
    }

    public class ReadonlyValueResolver : IValueResolver<ProcessDTO, Process, string>
    {
        public string Resolve(ProcessDTO source, Process destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(destination.Creator))
            {
                return destination.Creator;
            }

            return source.Creator;
        }
    }

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            Customer PreserveCustomer(PersonAddressTel s, Customer c)
            {
                if (s == null)
                {
                    return c;
                }
                else
                {
                    return MappingProfile.MapperInstance.Map<Customer>(s);
                }
            }

            this.CreateMap<OrderInstallation, InstallationSite>()
                         .ForMember(t => t.Id, s => s.Ignore())
                         .ForMember(t => t.City, s => s.MapFrom(d => d.Address != null ? d.Address.City : null))
                         .ForMember(t => t.Street, s => s.MapFrom(d => d.Address != null ? d.Address.Street : null))
                         .ForMember(t => t.Zip, s => s.MapFrom(d => d.Address != null ? d.Address.Zip : null))
                         .ForMember(t => t.Nr, s => s.MapFrom(d => d.Address != null ? d.Address.Nr : null))
                         .ForMember(t => t.Nre, s => s.MapFrom(d => d.Address != null ? d.Address.Nre : null));

            this.CreateMap<InstallationSite, OrderInstallation>()
                         .ForMember(t => t.Tel, s => s.MapFrom(d => d.Tel != null ? Tel.GetTel(d.Tel) : null));

            this.CreateMap<EvnDTO, Evn>()
                .ForMember(t => t.CustomerId, s => s.Ignore());
            this.CreateMap<Evn, EvnDTO>();

            this.CreateMap<IdentificationDTO, Identification>()
                .ForMember(t => t.CustomerId, s => s.Ignore());
            this.CreateMap<Identification, IdentificationDTO>();

            this.CreateMap<ConsentDTO, Consent>()
                .ForMember(t => t.CustomerId, s => s.Ignore());
            this.CreateMap<Consent, ConsentDTO>();

            this.CreateMap<OrderDelivery, DeliverySite>()
                .ForMember(t => t.City, s => s.MapFrom(d => d.Address != null ? d.Address.City : null))
                .ForMember(t => t.Street, s => s.MapFrom(d => d.Address != null ? d.Address.Street : null))
                .ForMember(t => t.Zip, s => s.MapFrom(d => d.Address != null ? d.Address.Zip : null))
                .ForMember(t => t.Nr, s => s.MapFrom(d => d.Address != null ? d.Address.Nr : null))
                .ForMember(t => t.Nre, s => s.MapFrom(d => d.Address != null ? d.Address.Nre : null))
                .ForMember(t => t.Tel, s => s.MapFrom(d => d.Tel != null ? d.Tel.ToString() : null))
                .ForMember(t => t.Firstname, s => s.MapFrom(d => d.Person != null ? d.Person.Firstname : null))
                .ForMember(t => t.Surname, s => s.MapFrom(d => d.Person != null ? d.Person.Surname : null))
                .ForMember(t => t.SalutationId, s => s.MapFrom(d => d.Person != null ? d.Person.Salutation : 0));

            this.CreateMap<Order, OrderBoDTO>()
               .ForMember(t => t.ActivationType, s => s.MapFrom(x => x.ActivationType))
               .ForMember(t => t.BrandId, s => s.MapFrom(x => x.BrandId))
               .ForMember(t => t.BusinessCase, s => s.MapFrom(x => x.BusinessCase));

            this.CreateMap<DeliverySite, OrderDelivery>()
                .ForMember(t => t.Tel, s => s.MapFrom(d => d.Tel != null ? Tel.GetTel(d.Tel) : null))
                .ForMember(t => t.Address, s => s.MapFrom(d => d.GetAddress()))
                .ForMember(t => t.Person, s => s.MapFrom(d => new Person()
                {
                    Firstname = d.Firstname,
                    Surname = d.Surname,
                    Salutation = (ESalutation)d.SalutationId
                }));

            this.CreateMap<ProcessDTO, Process>()
                .ForMember(t => t.Creator, o => o.SetMappingOrder(0))
                .ForMember(t => t.Orders, o => o.SetMappingOrder(1))
                .ForMember(t => t.Creator, s => s.MapFrom<ReadonlyValueResolver>())
                .ForMember(t => t.Orders, s => s.MapFrom<OrderResolver>());

            this.CreateMap<OrderDTO, Order>()
                .ForMember(t => t.PortationTypeId, s => s.MapFrom(d => d.PortingType))
                .ForMember(t => t.DeliveryTypeId, s => s.MapFrom(d => d.DeliveryType))
                .ForMember(t => t.PortationNumberTypeId, s => s.MapFrom(d => d.PortingNumberType))
                .ForMember(t => t.Products, s => s.Ignore())
                .ForMember(t => t.MnpCustomer, s => s.MapFrom((s, d, c) => PreserveCustomer(s.MnpCustomer, d.MnpCustomer)))
                .ForMember(t => t.AccessOwner, s => s.MapFrom((s, d, c) => PreserveCustomer(s.AccessOwner, d.AccessOwner)))
                 .ForMember(t => t.PromoCode, s => s.MapFrom(d => d.PromoCode));

            // 2023-08-30 sm => Selection added
            this.CreateMap<Order, OrderDTO>()
                .ForMember(t => t.Selection, s => s.MapFrom(d => d.GetTree()))
                .ForMember(t => t.DeliveryType, s => s.MapFrom(d => (EActionAddressType?)d.DeliveryTypeId))
                .ForMember(t => t.PortingNumberType, s => s.MapFrom(d => d.PortationNumberTypeId.HasValue ? (EPortingNumberType?)d.PortationNumberTypeId.Value : null))
                .ForMember(t => t.PortingType, s => s.MapFrom(d => d.PortationTypeId.HasValue ? (EPortingType?)d.PortationTypeId.Value : null));

            this.CreateMap<OrderConfigDTO, OrderConfig>()
                .ForMember(t => t.Firstname, s => s.MapFrom(d => (d.Customer != null ? d.Customer.Firstname : null)))
                .ForMember(t => t.Surname, s => s.MapFrom(d => (d.Customer != null ? d.Customer.Surname : null)))
                .ForMember(t => t.Birthday, s => s.MapFrom(d => (d.Customer != null ? d.Customer.Birthday : null)));

            this.CreateMap<Customer, CustomerDTO>()
              .ForMember(
                  dest => dest.Address,
                  opt => opt.MapFrom(
                  src => new Light.Easy.Domain.Shared.Models.Address
                  {
                      City = src.City,
                      Zip = src.Zip,
                      Nr = src.Nr,
                      Street = src.Street,
                      AddressId = src.AddressId,
                      Nre = src.Nre

                      // District = src.Nre
                  }))
              .ForMember(t => t.Tel, s => s.MapFrom(d => Tel.GetTel(d.Tel)));

            this.CreateMap<Customer, PersonAddressTel>()
              .ForMember(
                  dest => dest.Address,
                  opt => opt.MapFrom(
                  src => new Light.Easy.Domain.Shared.Models.Address
                  {
                      City = src.City,
                      Zip = src.Zip,
                      Nr = src.Nr,
                      Street = src.Street
                  }))
              .ForMember(t => t.Tel, s => s.MapFrom(d => Tel.GetTel(d.Tel)));

            this.CreateMap<ContractDTO, Contract>();

            this.CreateMap<ProductDTO, Product>()
                .ForMember(t => t.HardwareId, s => s.MapFrom(d => d.Hardware == null || d.Hardware.Count == 0 ? null : d.Hardware[0].Id))
                .ForMember(t => t.ProductId, s => s.MapFrom(d => d.Id));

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

            this.CreateMap<PaymentDTO, Domain.Payment>()
                .ForMember(t => t.Id, s => s.Ignore());

            this.CreateMap<Payment, PaymentDTO>();

            // reverse
            this.CreateMap<Process, ProcessDTO>();

            this.CreateMap<CustomerDTO, Customer>()
               .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address != null ? src.Address.City : null))
               .ForMember(dest => dest.Nr, opt => opt.MapFrom(src => src.Address != null ? src.Address.Nr : null))
               .ForMember(dest => dest.Zip, opt => opt.MapFrom(src => src.Address != null ? src.Address.Zip : null))
               .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address != null ? src.Address.Street : null))
                .ForMember(dest => dest.Nre, opt => opt.MapFrom(src => src.Address != null ? src.Address.Nre : null))
               .ForMember(dest => dest.AddressId, opt => opt.MapFrom(src => src.Address != null ? src.Address.AddressId : null));

            this.CreateMap<PersonAddressTel, Customer>()
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address == null ? null : s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address == null ? null : s.Address.City))
                .ForMember(d => d.Zip, o => o.MapFrom(s => s.Address == null ? null : s.Address.Zip))
                .ForMember(d => d.Nr, o => o.MapFrom(s => s.Address == null ? null : s.Address.Nr))
                .ForMember(d => d.AddressId, o => o.MapFrom(s => s.Address == null ? null : s.Address.AddressId))
                .ForMember(d => d.Tel, o => o.MapFrom(s => s.Tel == null ? null : s.Tel.ToString()));

            this.CreateMap<Customer, PersonAddressTel>()
                .ForMember(d => d.Address, o => o.MapFrom(s => s.GetAddress()))
                .ForMember(d => d.Tel, o => o.MapFrom(s => Tel.GetTel(s.Tel)));

            this.CreateMap<Contract, ContractDTO>();

            this.CreateMap<Domain.Document, DocumentDTO>()
                .ReverseMap();

            this.CreateMap<DocumentDTO, Easy.Domain.Shared.Models.Document>();

            this.CreateMap<Product, ProductDTO>();

            this.CreateMap<BookableProduct, ProductDTO>();

            this.CreateMap<BookedProduct, ProductDTO>();

            this.CreateMap<Option, OptionDTO>();

            this.CreateMap<OrderConfig, OrderConfigDTO>()
                   .ForMember(
                  dest => dest.Customer,
                  opt => opt.MapFrom(
                  src => new Person
                  {
                      Firstname = src.Firstname,
                      Surname = src.Surname,
                      Birthday = src.Birthday
                  }));

            this.CreateMap<OrderHistory, OrderHistoryDTO>().ReverseMap();
            /*
                .AfterMap((s, d) =>
                {
                    if (s.DifferentCustomer == true)
                    {
                        d.Customer = new Easy.Domain.Shared.Models.PersonAddressTel()
                        {
                            Firstname = s.Firstname,
                            Surname = s.Surname,
                            Salutation = (ESalutation)s.SalutationId,
                            Birthday = s.Birthday
                        };
                    }
                });
            */

            this.CreateMap<HardwareContract, HardwareContractDTO>()
                .ForMember(t => t.StatusKey, s => s.MapFrom(d => System.Enum.Parse(typeof(EHardwareContractStatus), d.StatusKey)));

            this.CreateMap<UpdateContractRequestDTO, Contract>();

            this.CreateMap<DigitalSignArchive, DigitalSignArchiveDTO>()
                .ReverseMap();
        }
    }
}
