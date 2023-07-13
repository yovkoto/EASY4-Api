namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.EPM.Domain.Filter;

    public interface IProductRepository : IReadWriteRepository<Product>
    {
        Task<LinqFilterResponse> LinqFilter(ProductFilterCriteria model);
    }
}
