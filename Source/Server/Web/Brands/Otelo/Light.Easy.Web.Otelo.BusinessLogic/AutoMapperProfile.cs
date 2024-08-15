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
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;
    using Light.Easy.Web.Otelo.Domain.Model.Store;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<MnpInfo, MnpStatusSummary>();

            this.CreateMap<Domain.Model.Customer.Customer, CustomerDTO>()
                .ForMember(t => t.Market, s => s.MapFrom(d => d.Context.Market));

            this.CreateMap<Domain.Model.Customer.Contract, ContractDTO>();

            this.CreateMap<Domain.Model.Base.Address, Address>();

            this.CreateMap<Domain.Model.Base.Payment, PaymentDTO>();

            this.CreateMap<Domain.Model.Store.Product, ProductDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Id.ToString()));

            this.CreateMap<Otelo.Domain.Model.Customer.Consumption, ConsumptionDTO>();

            this.CreateMap<ProductDTO, Domain.Model.Customer.BookedProduct>();

            this.CreateMap<ProductDTO, BookableTariff>()
                .ForMember(t => t.Id, s => s.MapFrom(d => int.Parse(d.Id)));

            this.CreateMap<ProductDTO, BookedTariff>()
                .ForMember(t => t.Id, s => s.MapFrom(d => int.Parse(d.Id)));

            this.CreateMap<BookableProduct, ProductDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Id.ToString()));

            this.CreateMap<HardwareDTO, Domain.Model.Store.Hardware>()
                .ForMember(t => t.HardwareClass, s => s.MapFrom(d => d.Id))
                .ForMember(t => t.Name, s => s.MapFrom(d => d.Name))
                .ForMember(t => t.MonthlyFee, s => s.MapFrom(d => d.MonthlyFee == null ? 0 : d.MonthlyFee.Price));

            this.CreateMap<OptionDTO, TariffOption>();

            this.CreateMap<BookedTariff, ProductDTO>();

            this.CreateMap<BookableTariff, ProductDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Id.ToString()))
                .ForMember(t => t.Hardware, s => s.MapFrom(d => d.Hardware))
                .ForMember(t => t.Mnp, s => s.MapFrom(d => d.CanMnp))
                .ForMember(t => t.MonthlyFee, s => s.MapFrom(d => new FeeDTO(d.BasicFee ?? 0)));

            this.CreateMap<Domain.Model.Store.Hardware, HardwareDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.HardwareClass))
                .ForMember(t => t.Name, s => s.MapFrom(d => d.Name));

            this.CreateMap<TariffOption, OptionDTO>()
                .ForMember(t => t.Type, s => s.MapFrom(d => EServiceType.option));

            this.CreateMap<Promotion, OptionDTO>()
                .ForMember(t => t.Id, s => s.MapFrom(d => d.Id));

            this.CreateMap<Domain.Model.Consent.ConsentsModel, CustomerConsents>();

            this.CreateMap<Domain.Model.Document.Document, DocumentDTO>();

            this.CreateMap<TariffOption, OptionDTO>();

            this.CreateMap<Promotion, OptionDTO>()
                .ForMember(t => t.Type, s => s.MapFrom(x => EServiceType.promotion))
                .ForMember(t => t.Mandatory, s => s.MapFrom(x => x.PromotionType == Domain.Enums.EPromotionType.inclusive ? true : false));

            this.CreateMap<HardwareClass, HardwareDTO>()
                .ForMember(t => t.ActivationFee, s => s.MapFrom(d => d.fee));

            this.CreateMap<int, FeeDTO>()
                .ForMember(t => t.Price, s => s.MapFrom(d => d));

            this.CreateMap<CustomerConsentsModel, ConsentsDTO>();

            this.CreateMap<PossibleDismissal, PossibleDismissalDTO>();
            this.CreateMap<PendingDismissal, PendingDismissalDTO>();
            this.CreateMap<PossibleDismissalReason, PossibleDismissalReasonDTO>();
            this.CreateMap<CustomerContractDismissalCancellation, CustomerContractDismissalCancellationDTO>();

            // this.CreateMap<FeeDTO, int>()
            //    .ForMember(t => t, s => s.MapFrom(d => d.price));
        }
    }
}
