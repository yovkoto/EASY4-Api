namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IProductService : IReadWriteService<Product>
    {
        Task<Product> GetCached(string key);

        public IEnumerable<PropertyType> GetPropertyTypes();
    }
}
