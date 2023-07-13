namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IPropertyService : IReadWriteService<PropertyType>
    {
        Task UpdatePropertyValue(PropertyDTO entity);

        Task<ProductProperty> GetProductPropertyValue(int productId, int propertyId);

        Task<ProductProperty> Add(ProductProperty model);
    }
}
