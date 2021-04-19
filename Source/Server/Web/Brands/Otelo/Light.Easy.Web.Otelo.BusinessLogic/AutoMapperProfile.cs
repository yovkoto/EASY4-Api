namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Store;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Domain.Model.Customer.Customer, CustomerDTO>()
                .ForMember(t => t.market, s => s.MapFrom(d => d.context.market));

            this.CreateMap<Domain.Model.Customer.Contract, ContractDTO>();

            this.CreateMap<Domain.Model.Base.Address, Address>();

            this.CreateMap<Domain.Model.Base.Payment, Easy.Domain.Shared.Models.PaymentDTO>();

            this.CreateMap<Domain.Model.Store.Product, ProductDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.id.ToString()));

            this.CreateMap<Otelo.Domain.Model.Customer.Consumption, ConsumptionDTO>();

            this.CreateMap<ProductDTO, Domain.Model.Customer.BookedProduct>();

            this.CreateMap<ProductDTO, BookableTariff>()
                .ForMember(t => t.id, s => s.MapFrom(d => int.Parse(d.id)));

            this.CreateMap<ProductDTO, BookedTariff>()
                .ForMember(t => t.id, s => s.MapFrom(d => int.Parse(d.id)));

            this.CreateMap<BookableProduct, ProductDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.id.ToString()));

            this.CreateMap<HardwareDTO, Domain.Model.Store.Hardware>()
                .ForMember(t => t.hardwareClass, s => s.MapFrom(d => d.id))
                .ForMember(t => t.name, s => s.MapFrom(d => d.name))
                .ForMember(t => t.monthlyFee, s => s.MapFrom(d => d.monthlyFee == null ? 0 : d.monthlyFee.price));

            this.CreateMap<OptionDTO, TariffOption>();

            this.CreateMap<BookableTariff, ProductDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.id.ToString()))
                .ForMember(t => t.hardware, s => s.MapFrom(d => d.hardware))
                .ForMember(t => t.mnp, s => s.MapFrom(d => d.CanMnp))
                .ForMember(t => t.monthlyFee, s => s.MapFrom(d => new FeeDTO(d.basicFee)));

            this.CreateMap<Domain.Model.Store.Hardware, HardwareDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.hardwareClass))
                .ForMember(t => t.name, s => s.MapFrom(d => d.name));

            this.CreateMap<TariffOption, OptionDTO>()
                .ForMember(t => t.type, s => s.MapFrom(d => EServiceType.option));

            this.CreateMap<Promotion, OptionDTO>()
                .ForMember(t => t.id, s => s.MapFrom(d => d.id));

            this.CreateMap<Domain.Model.Consent.Consents, CustomerConsents>();

            this.CreateMap<Domain.Model.Document.Document, DocumentDTO>();

            this.CreateMap<TariffOption, OptionDTO>();

            this.CreateMap<Promotion, OptionDTO>();

            this.CreateMap<HardwareClass, HardwareDTO>()
                .ForMember(t => t.activationFee, s => s.MapFrom(d => d.fee));

            this.CreateMap<int, FeeDTO>()
                .ForMember(t => t.price, s => s.MapFrom(d => d));

            //this.CreateMap<FeeDTO, int>()
            //    .ForMember(t => t, s => s.MapFrom(d => d.price));
        }
    }
}
