namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.EPM.Domain.Filter;
    using System.Threading.Tasks;

    public interface IProductRepository : IReadWriteRepository<Product>
    {
        Task<LinqFilterResponse> LinqFilter(ProductFilterCriteria model);
    }
}
