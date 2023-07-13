namespace Light.Easy.Web.EPM.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;

    public interface IPropertyService : IReadWriteService<PropertyType>
    {
        Task UpdatePropertyValue(PropertyDTO entity);

        Task<ProductProperty> GetProductPropertyValue(int productId, int propertyId);

        Task<ProductProperty> Add(ProductProperty model);
    }
}
