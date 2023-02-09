namespace Light.Easy.Shop.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.DTO;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Order, OrderDTO>()
                .ForMember(d => d.Address.Zip, src => src.MapFrom(o => o.Zip))
                .ForMember(d => d.Address.City, src => src.MapFrom(o => o.City))
                .ForMember(d => d.Address.Street, src => src.MapFrom(o => o.Street))
                .ForMember(d => d.Address.Nr, src => src.MapFrom(o => o.Nr));

            this.CreateMap<OrderDTO, Order>()
                .ForMember(d => d.Zip, src => src.MapFrom(o => o.Address.Zip))
                .ForMember(d => d.City, src => src.MapFrom(o => o.Address.City))
                .ForMember(d => d.Street, src => src.MapFrom(o => o.Address.Street))
                .ForMember(d => d.Nr, src => src.MapFrom(o => o.Address.Nr));

            this.CreateMap<Product, ProductDTO>();
            this.CreateMap<ProductDTO, Product>();
        }
    }
}
