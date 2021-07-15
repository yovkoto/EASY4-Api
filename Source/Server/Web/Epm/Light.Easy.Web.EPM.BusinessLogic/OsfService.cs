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
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task Add(OsfPropertyMap entity) 
        {
            await this.mainRepository.Add(entity);
        }
        public IEnumerable<OsfPropertyMap> AddRange(IEnumerable<OsfPropertyMap> entities) => throw new NotImplementedException();
        public Task<OsfPropertyMap> All() => throw new System.NotImplementedException();
        public void Clear() => throw new NotImplementedException();
        public async Task<IEnumerable<OsfPropertyMap>> Get() => await this.mainRepository.Query().ToListAsync();
        public async Task<OsfPropertyMap> GetById(int key) => await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Id == key);
        public Task<OsfPropertyMap> GetByKey(string key) => throw new NotImplementedException();

        public IEnumerable<OsfPropertyMap> GetPropertyMaps()
        {
            return this.dbContext.OsfPropertyMaps.ToList();
        }

        public Task Remove(OsfPropertyMap entity) => throw new NotImplementedException();
        public async Task RemoveByKey(int key)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == key);

            if (existing == null)
            {
                throw new ArgumentNullException("Option does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }
        public async Task Update(OsfPropertyMap entity)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existing == null)
            {
                throw new ArgumentNullException("Option does not exist!");
            }

            await this.mainRepository.Update(entity);
        }
    }
}
