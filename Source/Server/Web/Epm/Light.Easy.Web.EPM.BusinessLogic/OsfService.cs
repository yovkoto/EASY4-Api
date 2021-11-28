namespace Light.Easy.Web.EPM.BusinessLogic
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.EPM.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class OsfService : IOsfService
    {
        private readonly IOsfRepository mainRepository;
        private readonly EpmDbContext dbContext;

        public OsfService(EpmDbContext dbContext, IOsfRepository mainRepository)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }

        public async Task<OsfPropertyMap> Add(OsfPropertyMap entity) => await this.mainRepository.Add(entity);

        public async Task<IEnumerable<OsfPropertyMap>> AddRange(IEnumerable<OsfPropertyMap> entities) => await this.mainRepository.AddRange(entities);

        public void Clear() => throw new NotImplementedException();

        public async Task<IEnumerable<OsfPropertyMap>> Get() => await this.mainRepository.Get();

        public async Task<OsfPropertyMap> GetByKey(params object[] keyValues) => await this.mainRepository.GetByKey(keyValues);

        public IEnumerable<OsfPropertyMap> GetPropertyMaps() => this.dbContext.OsfPropertyMaps.ToList();

        public async Task Update(OsfPropertyMap entity)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existing == null)
            {
                throw new ArgumentNullException("Option does not exist!");
            }

            await this.mainRepository.Update(entity);
        }

        public async Task Remove(OsfPropertyMap entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Option does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }
    }
}
