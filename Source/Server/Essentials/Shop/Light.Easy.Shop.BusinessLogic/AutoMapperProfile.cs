namespace Light.Easy.Shop.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.DTO;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Order, OrderDTO>();
            this.CreateMap<OrderDTO, Order>();

            this.CreateMap<Product, ProductDTO>();
            this.CreateMap<ProductDTO, Product>();
        }
    }
}
