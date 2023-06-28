namespace Light.Easy.Web.EPM.BusinessLogic
{
    using Light.Easy.Domain.Data;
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
        private readonly EpmDbContext dbContext;

        public PropertyService(IPropertyRepository mainRepository, EpmDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }
        public async Task<PropertyType> Add(PropertyType entity) => await this.mainRepository.Add(entity);
        public Task<IEnumerable<PropertyType>> AddRange(IEnumerable<PropertyType> entities) => throw new NotImplementedException();
        public void Clear() => throw new NotImplementedException();
        public Task<IEnumerable<PropertyType>> Get() => this.mainRepository.Get();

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
    }
}
