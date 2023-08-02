namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.EPM.Domain.Filter;

    public interface IProductService : IReadWriteService<Product>
    {
        Task<Product> GetCached(string key);

        public IEnumerable<PropertyType> GetPropertyTypes();

        Task<LinqFilterResponse> LinqFilter(ProductFilterCriteria model);

        Task<Product> GetById(int id);

        Task<IEnumerable<ProductFamily>> GetProductFamiliesNames();

        Task<IEnumerable<ProductCategory>> GetProductCategories();

        Task<GetCmSupport> GetCmExport();
    }
}
