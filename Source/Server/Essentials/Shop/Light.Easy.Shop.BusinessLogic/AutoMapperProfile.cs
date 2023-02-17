namespace Light.Easy.Shop.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.DTO;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Order, ShopOrderDTO>()
                .ForPath(d => d.Address.Zip, src => src.MapFrom(o => o.Zip))
                .ForPath(d => d.Address.City, src => src.MapFrom(o => o.City))
                .ForPath(d => d.Address.Street, src => src.MapFrom(o => o.Street))
                .ForPath(d => d.Address.Nr, src => src.MapFrom(o => o.Nr))
                .ForMember(d => d.StatusText, o => o.MapFrom(x => x.StatusType == null ? null : x.StatusType.Name))
                .ForMember(d => d.Products, src => src.MapFrom(o => o.Products));

            this.CreateMap<ShopOrderDTO, Order>()
                .ForMember(d => d.Zip, src => src.MapFrom(o => o.Address.Zip))
                .ForMember(d => d.City, src => src.MapFrom(o => o.Address.City))
                .ForMember(d => d.Street, src => src.MapFrom(o => o.Address.Street))
                .ForMember(d => d.Nr, src => src.MapFrom(o => o.Address.Nr))
                .ForMember(d => d.Products, src => src.Ignore());

            this.CreateMap<OrderProduct, ShopProductDTO>()
                .ForMember(d => d.Id, src => src.MapFrom(op => op.Product.Id))
                .ForMember(d => d.Name, src => src.MapFrom(op => op.Product.Name));

            this.CreateMap<Product, ShopProductDTO>();
            this.CreateMap<ShopProductDTO, Product>();
        }
    }
}
