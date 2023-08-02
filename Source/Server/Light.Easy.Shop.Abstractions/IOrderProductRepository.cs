namespace Light.Easy.Shop.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Shop.Domain;

    public interface IOrderProductRepository : IReadWriteRepository<OrderProduct>
    {

    }
}
