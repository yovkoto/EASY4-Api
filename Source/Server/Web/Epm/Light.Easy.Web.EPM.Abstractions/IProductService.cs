namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;

    public interface IProductService : IReadWriteService<Product, int>
    {
    }
}
