namespace Light.Easy.Web.EPM.BusinessLogic
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.EPM.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository mainRepository;
        private readonly IProductPropertyRepository productPropRepository;
        private readonly EpmDbContext dbContext;

        public PropertyService(
            IPropertyRepository mainRepository,
            EpmDbContext dbContext,
            IProductPropertyRepository productPropRepository)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
            this.productPropRepository = productPropRepository;
        }
        public async Task<PropertyType> Add(PropertyType entity) => await this.mainRepository.Add(entity);
        public Task<IEnumerable<PropertyType>> AddRange(IEnumerable<PropertyType> entities) => throw new NotImplementedException();
        public void Clear() => throw new NotImplementedException();
        public async Task<IEnumerable<PropertyType>> Get() => await this.mainRepository.Get();

        public async Task<ProductProperty> GetProductPropertyValue(int productId, int propertyId)
        {
            var value = await dbContext.ProductProperty.FirstOrDefaultAsync(x => x.ProductId == productId && x.PropertyId == propertyId);

            return value;
        }

        public async Task<ProductProperty> Add(ProductProperty model)
        => await this.productPropRepository.Add(model);

        public async Task<PropertyType> GetByKey(params object[] keyValues)
        => await this.mainRepository.Query()
                .Where(x => x.Id == (int)keyValues[0])
                .FirstOrDefaultAsync();

        public async Task Remove(PropertyType entity) => await this.mainRepository.Remove(entity);
        public async Task RemoveByKey(params object[] keyValues)
        {
            var existingProp = await this.mainRepository.GetByKey(keyValues);

            if (existingProp == null)
            {
                throw new ArgumentNullException("Property doest not exist!");
            }

            await this.mainRepository.Remove(existingProp);
        }
        public async Task Update(PropertyType entity)
        {
            var existingProp = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existingProp == null)
            {
                throw new ArgumentNullException("Property doest not exist!");
            }

            await this.mainRepository.Update(existingProp);
        }

        public async Task UpdatePropertyValue(PropertyDTO entity)
        {
            var existingPropValue = await this.dbContext.ProductProperty.FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existingPropValue == null)
            {
                throw new ArgumentNullException("Property value does not exist");
            }

            existingPropValue.Value = entity.Value;

            await this.productPropRepository.Update(existingPropValue);
        }
    }
}
