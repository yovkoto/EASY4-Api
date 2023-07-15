namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Data;

    public interface IProductPropertyRepository : IReadWriteRepository<ProductProperty>
    {
    }
}
