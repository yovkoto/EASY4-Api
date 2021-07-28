namespace Light.Easy.EPM.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class OptionService : IOptionService
    {
        private readonly IOptionRepository mainRepository;

        public OptionService(IOptionRepository mainRepository)
        {
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task Add(Option entity)
        {
            await this.mainRepository.Add(entity);
        }
        public IEnumerable<Option> AddRange(IEnumerable<Option> entities) => throw new NotImplementedException();

        public async Task<Option> All()
        {
            return await this.mainRepository.Query()
                .Include(x => x.ExcludesOptions)
                .FirstOrDefaultAsync();
        }

        public void Clear() => throw new NotImplementedException();

        public async Task<IEnumerable<Option>> Get()
        {
            return await this.mainRepository.Query().ToListAsync();
        }

        public async Task<Option> GetById(int key)
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Id == key);
        }

        public async Task<Option> GetByKey(string key)
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Key == key);
        }

        public Task Remove(Option entity) => throw new NotImplementedException();

        public async Task RemoveByKey(int key)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == key);

            if (existing == null)
            {
                throw new ArgumentNullException("Option does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }
        public async Task Update(Option entity)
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
